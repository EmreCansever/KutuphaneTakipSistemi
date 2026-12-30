Unicode true
!include "MUI2.nsh"

!define UYGULAMA "Kütüphane Takip Sistemi"
!define SURUM "1.0.0"
!define YAYINCI "Emre Cansever"
!define EXE "KutuphaneTakip.exe"
!define KAYIT "Software\Microsoft\Windows\CurrentVersion\Uninstall\KutuphaneTakipSistemi"

!ifndef CIKTI
  !define CIKTI "KutuphaneTakip_Kurulum_${SURUM}.exe"
!endif

Name "${UYGULAMA}"
OutFile "${CIKTI}"
InstallDir "$LOCALAPPDATA\Programs\KutuphaneTakip"
InstallDirRegKey HKCU "Software\KutuphaneTakipSistemi" "KurulumKlasoru"
RequestExecutionLevel user
SetCompressor /SOLID lzma
BrandingText "${UYGULAMA} ${SURUM}"

VIProductVersion "${SURUM}.0"
VIAddVersionKey /LANG=1055 "ProductName" "${UYGULAMA}"
VIAddVersionKey /LANG=1055 "FileDescription" "${UYGULAMA} Kurulumu"
VIAddVersionKey /LANG=1055 "FileVersion" "${SURUM}"
VIAddVersionKey /LANG=1055 "ProductVersion" "${SURUM}"
VIAddVersionKey /LANG=1055 "CompanyName" "${YAYINCI}"
VIAddVersionKey /LANG=1055 "LegalCopyright" "YMH219 Nesne Tabanlı Programlama dönem projesi"

!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "${UYGULAMA} Kurulumuna Hoş Geldiniz"
!define MUI_WELCOMEPAGE_TEXT "Bu sihirbaz ${UYGULAMA} ${SURUM} uygulamasını bilgisayarınıza kuracaktır.$\r$\n$\r$\nUygulama .NET çalışma zamanını içinde barındırır; ayrıca .NET veya veritabanı sunucusu kurmanız gerekmez.$\r$\n$\r$\nDemo girişi: admin / admin123$\r$\n$\r$\nDevam etmek için İleri'ye tıklayın."
!define MUI_FINISHPAGE_RUN "$INSTDIR\${EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "${UYGULAMA} uygulamasını şimdi başlat"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"

Section "Uygulama" SecUygulama
  SectionIn RO
  SetOutPath "$INSTDIR"
  File /r "../KutuphaneTakip.UI/bin/Yayin/*.*"

  WriteUninstaller "$INSTDIR\Kaldir.exe"
  WriteRegStr HKCU "Software\KutuphaneTakipSistemi" "KurulumKlasoru" "$INSTDIR"
  WriteRegStr HKCU "${KAYIT}" "DisplayName" "${UYGULAMA}"
  WriteRegStr HKCU "${KAYIT}" "DisplayVersion" "${SURUM}"
  WriteRegStr HKCU "${KAYIT}" "Publisher" "${YAYINCI}"
  WriteRegStr HKCU "${KAYIT}" "DisplayIcon" "$INSTDIR\${EXE}"
  WriteRegStr HKCU "${KAYIT}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
  WriteRegDWORD HKCU "${KAYIT}" "NoModify" 1
  WriteRegDWORD HKCU "${KAYIT}" "NoRepair" 1

  CreateDirectory "$SMPROGRAMS\${UYGULAMA}"
  CreateShortcut "$SMPROGRAMS\${UYGULAMA}\${UYGULAMA}.lnk" "$INSTDIR\${EXE}"
  CreateShortcut "$SMPROGRAMS\${UYGULAMA}\Kaldır.lnk" "$INSTDIR\Kaldir.exe"
  CreateShortcut "$DESKTOP\${UYGULAMA}.lnk" "$INSTDIR\${EXE}"
SectionEnd

Section "Uninstall"
  Delete "$DESKTOP\${UYGULAMA}.lnk"
  RMDir /r "$SMPROGRAMS\${UYGULAMA}"
  RMDir /r "$INSTDIR"
  DeleteRegKey HKCU "${KAYIT}"
  DeleteRegKey HKCU "Software\KutuphaneTakipSistemi"
SectionEnd
