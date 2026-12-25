# REFLEC M 빌드 환경 메모

## Y700 4세대 기준

Lenovo Legion Y700 (Gen 4)의 확인된 디스플레이 사양은 8.8인치, 1904×3040 픽셀, 16:10 비율, 165Hz입니다.

Source: https://www.gsmarena.com/lenovo_legion_y700_(gen_4)-13993.php

## Unity 설치 시도

프로젝트 요구 버전은 Unity 2022.3.62f3입니다. 공식 Unity Linux 아카이브 다운로드를 시도했으나 ARM64 샌드박스에서 3.95GB 파일 다운로드가 약 124MB 지점에서 연결 종료되어 압축이 실패했습니다. 현재 샌드박스 아키텍처는 `aarch64/arm64`이며 사용할 수 있는 x86_64 Cloud Computer가 없어 Unity Linux 에디터 직접 실행은 적합하지 않습니다.

Project setup source: `scripts/setup-unity-linux.sh`
Unity release source: https://unity.com/releases/editor/whats-new/2022.3.62f3
Unity Hub CLI source: https://docs.unity.com/en-us/hub/use-hub-cli

## 원격 빌드 우회 경로

`.github/workflows/android-build.yml`에 GitHub Actions + `game-ci/unity-builder@v4` 기반 수동 실행 워크플로를 추가했습니다. Unity 2022.3.62f3에서 `ReflecBeatSimulator.EditorTools.AndroidBuild.BuildEmulator`를 실행해 Y700에 설치 가능한 ARM64 debug APK `Build/Android/reflec-m-emulator-dev.apk`를 Artifact로 업로드합니다.

Workflow source: https://github.com/game-ci/unity-builder
