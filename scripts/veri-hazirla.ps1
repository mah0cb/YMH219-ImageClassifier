# TensorFlow flower_photos veri setini indirir ve küçük bir alt küme hazırlar.
# Her sınıftan dosya adına göre sıralanmış ilk 150 görsel data/train, sonraki 30 görsel data/test klasörüne kopyalanır.
# Çalıştırma (repo kök klasöründe): powershell -ExecutionPolicy Bypass -File scripts\veri-hazirla.ps1

$ErrorActionPreference = 'Stop'
$kok = Split-Path -Parent $PSScriptRoot
$veri = Join-Path $kok 'data'
$arsiv = Join-Path $veri 'flower_photos.tgz'
$ham = Join-Path $veri 'raw'
$egitimSayisi = 150
$testSayisi = 30

New-Item -ItemType Directory -Force $veri, $ham | Out-Null

if (-not (Test-Path $arsiv)) {
    Write-Host 'Veri seti indiriliyor (yaklaşık 220 MB)...'
    # Windows 10+ ile gelen curl.exe, Windows PowerShell'deki Invoke-WebRequest'ten çok daha hızlıdır.
    curl.exe -L --fail -o "$arsiv.part" 'https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz'
    if ($LASTEXITCODE -ne 0) { throw 'İndirme başarısız oldu.' }
    Move-Item "$arsiv.part" $arsiv
}

if (-not (Test-Path (Join-Path $ham 'flower_photos'))) {
    Write-Host 'Arşiv açılıyor...'
    tar -xzf $arsiv -C $ham
}

foreach ($klasor in 'train', 'test') {
    $hedef = Join-Path $veri $klasor
    if (Test-Path $hedef) { Remove-Item -Recurse -Force $hedef }
}

Get-ChildItem (Join-Path $ham 'flower_photos') -Directory | ForEach-Object {
    $dosyalar = Get-ChildItem $_.FullName -Filter *.jpg | Sort-Object Name
    $egitim = Join-Path $veri "train\$($_.Name)"
    $test = Join-Path $veri "test\$($_.Name)"
    New-Item -ItemType Directory -Force $egitim, $test | Out-Null
    $dosyalar | Select-Object -First $egitimSayisi | Copy-Item -Destination $egitim
    $dosyalar | Select-Object -Skip $egitimSayisi -First $testSayisi | Copy-Item -Destination $test
    Write-Host ("{0}: {1} eğitim, {2} test" -f $_.Name, $egitimSayisi, $testSayisi)
}

Write-Host 'Hazır: data\train ve data\test'
