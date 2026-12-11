function Get-ReviewFrameNames {
    param(
        [Parameter(Mandatory)] [string] $Directory,
        [Parameter(Mandatory)] [string[]] $Sources
    )

    $prefixes = foreach ($source in $Sources) {
        if ($source -eq 'study-case-patch-*') {
            $patches = @(Get-ChildItem -LiteralPath $Directory -File -Filter 'study-case-patch-*-000.png' |
                Where-Object Name -Match '^study-case-patch-[0-9]+-000\.png$' |
                Sort-Object { [int]($_.Name -split '-')[3] } -Descending)
            if (!$patches) { throw "Missing recorded study fire patches in $Directory" }
            $patches | ForEach-Object { $_.Name -replace '-000\.png$', '' }
        }
        else { $source }
    }

    $frames = [Collections.Generic.List[string]]::new()
    foreach ($prefix in $prefixes) {
        if ($prefix.EndsWith('.png')) {
            $still = Get-Item -LiteralPath (Join-Path $Directory $prefix) -ErrorAction Stop
            for ($hold = 0; $hold -lt [Math]::Ceiling(15 / 2.0); $hold++) {
                $frames.Add($still.Name)
            }
            continue
        }

        $start = 0
        $step = 1
        $digits = 3
        if ($prefix -eq 'sequence') { $start = 1; $step = 4; $digits = 5 }
        $pattern = '^' + [regex]::Escape($prefix) + '-[0-9]{' + $digits + '}\.png$'
        $recorded = @(Get-ChildItem -LiteralPath $Directory -File -Filter "$prefix-*.png" |
            Where-Object Name -Match $pattern |
            Sort-Object Name)
        if ($recorded.Count -lt 2) { throw "Expected a recorded sequence for '$prefix' in $Directory" }
        for ($index = 0; $index -lt $recorded.Count; $index++) {
            $number = ($start + $index * $step).ToString("D$digits")
            $expected = "$prefix-$number.png"
            if ($recorded[$index].Name -cne $expected) { throw "Missing evidence frame $expected in $Directory" }
            $frames.Add($expected)
        }
    }
    return $frames.ToArray()
}

function Write-ReviewConcatList {
    param(
        [Parameter(Mandatory)] [string] $Path,
        [Parameter(Mandatory)] [string] $Directory,
        [Parameter(Mandatory)] [string[]] $Frames
    )

    $playlist = [Collections.Generic.List[string]]::new()
    $playlist.Add('ffconcat version 1.0')
    foreach ($frame in $Frames) {
        $fullPath = (Join-Path $Directory $frame).Replace("'", "'\\''")
        $playlist.Add("file '$fullPath'")
    }
    # Evidence folders can be below a Traditional-Chinese project path, so an
    # ASCII concat list would silently turn its absolute paths into question marks.
    Set-Content -LiteralPath $Path -Value $playlist -Encoding utf8
}

function Write-ReviewVideo {
    param([string] $Directory, [string[]] $Sources, [string] $Output)
    $rate = 15
    $frames = Get-ReviewFrameNames -Directory $Directory -Sources $Sources
    $listPath = Join-Path ([IO.Path]::GetDirectoryName($Output)) (([IO.Path]::GetFileNameWithoutExtension($Output)) + '.ffconcat')
    Write-ReviewConcatList -Path $listPath -Directory $Directory -Frames $frames
    Invoke-ReviewProcess -Executable $Ffmpeg -TimeoutSeconds 120 -Arguments @(
        '-hide_banner', '-loglevel', 'error', '-f', 'concat', '-safe', '0', '-i', $listPath,
        '-vf', "settb=1/$rate,setpts=N", '-r', "$rate", '-an', '-c:v', 'libx264',
        '-pix_fmt', 'yuv420p', '-movflags', '+faststart', $Output
    )
}

function Write-ReviewComparisonVideo {
    param(
        [Parameter(Mandatory)] [string] $BaselineDirectory,
        [Parameter(Mandatory)] [string] $CandidateDirectory,
        [Parameter(Mandatory)] [System.Collections.IDictionary] $Phases,
        [Parameter(Mandatory)] [string] $Output
    )

    if ($Phases.Count -eq 0) { throw 'At least one comparison phase is required.' }
    $baselineAll = [Collections.Generic.List[string]]::new()
    $candidateAll = [Collections.Generic.List[string]]::new()
    $results = [Collections.Generic.List[object]]::new()
    foreach ($entry in $Phases.GetEnumerator()) {
        $name = [string]$entry.Key
        $sources = @($entry.Value)
        if ([string]::IsNullOrWhiteSpace($name) -or $sources.Count -eq 0) {
            throw 'Every comparison phase needs a name and at least one recorded source.'
        }
        $baselineFrames = @(Get-ReviewFrameNames -Directory $BaselineDirectory -Sources $sources)
        $candidateFrames = @(Get-ReviewFrameNames -Directory $CandidateDirectory -Sources $sources)
        $baselineCount = $baselineFrames.Count
        $candidateCount = $candidateFrames.Count
        $aligned = [Math]::Max($baselineFrames.Count, $candidateFrames.Count)
        while ($baselineFrames.Count -lt $aligned) { $baselineFrames += $baselineFrames[-1] }
        while ($candidateFrames.Count -lt $aligned) { $candidateFrames += $candidateFrames[-1] }
        $baselineFrames | ForEach-Object { $baselineAll.Add($_) }
        $candidateFrames | ForEach-Object { $candidateAll.Add($_) }
        $results.Add([pscustomobject][ordered]@{
            name = $name
            baselineFrames = $baselineCount
            candidateFrames = $candidateCount
            alignedFrames = $aligned
        })
    }

    $outputDirectory = [IO.Path]::GetDirectoryName($Output)
    $baseName = [IO.Path]::GetFileNameWithoutExtension($Output)
    $baselineList = Join-Path $outputDirectory "$baseName-baseline.ffconcat"
    $candidateList = Join-Path $outputDirectory "$baseName-candidate.ffconcat"
    Write-ReviewConcatList -Path $baselineList -Directory $BaselineDirectory -Frames $baselineAll.ToArray()
    Write-ReviewConcatList -Path $candidateList -Directory $CandidateDirectory -Frames $candidateAll.ToArray()
    Invoke-ReviewProcess -Executable $Ffmpeg -TimeoutSeconds 120 -Arguments @(
        '-hide_banner', '-loglevel', 'error',
        '-f', 'concat', '-safe', '0', '-i', $baselineList,
        '-f', 'concat', '-safe', '0', '-i', $candidateList,
        '-filter_complex', '[0:v]settb=1/15,setpts=N,setsar=1[left];[1:v]settb=1/15,setpts=N,setsar=1[right];[left][right]hstack=inputs=2[out]',
        '-map', '[out]', '-r', '15', '-an', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', $Output
    )
    Write-Output $results.ToArray()
}
