# this script (no longer) uses [gsudo](https://github.com/gerardog/gsudo)

param(
	[ValidateSet('Debug', 'Release')]
	[string]$Configuration = 'Debug'
)

Push-Location
Set-Location $PSScriptRoot

# no longer needs sudo
powershell {
	param($dir, $config)

	$maxRetries = 2
	$attempt = 0
	$success = $false

	while (-not $success -and $attempt -lt $maxRetries)
	{
		$attempt++
		Write-Host "Attempt $attempt of $maxRetries..." -ForegroundColor Cyan

		try
		{
			# Ensure failures are catchable
			$ErrorActionPreference = 'Stop'

			# Kill PowerToys
			Start-Job { Stop-Process -Name PowerToys* } | Wait-Job > $null

			Start-Sleep -Milliseconds 16

			$ptPath = Join-Path $env:LOCALAPPDATA 'PowerToys'
			$projectName = 'PowerAzureRun'
			$safeProjectName = 'PowerAzureRun'
			$binDir = Join-Path $dir "bin\x64\$config\net10.0-windows"
			$dest = "$env:LOCALAPPDATA\Microsoft\PowerToys\PowerToys Run\Plugins\$projectName"

			$files = @(
				"Community.PowerToys.Run.Plugin.$safeProjectName.deps.json",
				"Community.PowerToys.Run.Plugin.$safeProjectName.dll",
				"../../../../../AzureConfigParser/bin/$config/net10.0-windows/AzureConfigParser.dll",
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/$config/net10.0-windows/Newtonsoft.Json.dll",
				'plugin.json',
				'Images',
				"$safeProjectName.Shared.dll"
			)

			Write-Host "Deploying $config from: $binDir" -ForegroundColor Yellow
			Set-Location $binDir

			New-Item -ItemType Directory -Path $dest -Force | Out-Null
			Copy-Item $files $dest -Recurse -Force -ErrorAction Stop

			Start-Process "$ptPath\PowerToys.exe"

			$success = $true
			Write-Host "Deploy succeeded." -ForegroundColor Green
		}
		catch
		{
			if ($attempt -ge $maxRetries)
			{
				Write-Host "All retries exhausted." -ForegroundColor Red
				Write-Host $_
				(New-Object -ComObject WScript.Shell).Popup($_)
			}
		}
	}
} -args $PSScriptRoot, $Configuration > $null

Pop-Location
