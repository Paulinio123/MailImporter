param(
	[String]$config="",
	[String]$sourceDir=""
)

# Configuration
#$VSOutputDir = "C:\Users\gido.kleijweg\Documents\Visual Studio 2015\Projects\GetRobotPDFs\bin\Release\"
#$VSOutputDir = "$sourceDir\"
$VSOutputDir = $sourceDir
$BuildDir = "C:\Builds\Glyder.RobotAPIConnector"

if ($config -eq "Release")
{
	# Remove old build
	Write-Host "Removing old build in "$BuildDir
	Remove-Item -LiteralPath $BuildDir -Force -Recurse -ErrorAction SilentlyContinue

	# Copy new files of the forms app
	Write-Host "Copying files of the forms app"
	xcopy "$VSOutputDir" "$BuildDir" /e/h/c/i

	Write-Host "Removing unnecessary files and folders from the build folder"

	# Remove vshost files
	Remove-Item -LiteralPath $BuildDir -Filter *.vshost* -Force -Recurse -ErrorAction SilentlyContinue

	# Remove localization folders
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\de -Force -Recurse -ErrorAction SilentlyContinue
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\es -Force -Recurse -ErrorAction SilentlyContinue
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\fr -Force -Recurse -ErrorAction SilentlyContinue
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\nl -Force -Recurse -ErrorAction SilentlyContinue
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\pt -Force -Recurse -ErrorAction SilentlyContinue
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\zh-CN -Force -Recurse -ErrorAction SilentlyContinue
	#Remove-Item -LiteralPath C:\Builds\GlyderSMIService\zh-TW -Force -Recurse -ErrorAction SilentlyContinue

	# Remove all Powershell files from the build
	Remove-Item -LiteralPath C:\Builds\GlyderSMIService -Filter *.ps1 -Force -Recurse -ErrorAction SilentlyContinue
}
else
{
	Write-Host "Building a debug version, so no build is saved in "$BuildDir
}
