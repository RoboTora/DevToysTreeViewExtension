# DevToys Tree View Extension

[English](README.md) | [한국어](README.ko.md)

들여쓰기된 텍스트를 박스드로잉 트리 다이어그램으로 변환해주는 [DevToys](https://devtoys.app) 2.x 확장입니다 — [tree.nathanfriend.com](https://tree.nathanfriend.com)과 비슷한 동작을 DevToys 안에서.

## 예시

**입력** (`Tab` 키로 들여쓰기):

```
Edit me to generate
	a
		nice
			tree
				diagram!
				:)
	Use indentation
		to indicate
			file
			and
			folder
			nesting.
		- You can even
			- use
				- markdown
				- bullets!
```

**출력:**

```
Edit me to generate/
├── a/
│   └── nice/
│       └── tree/
│           ├── diagram!
│           └── :)
└── Use indentation/
    ├── to indicate/
    │   ├── file
    │   ├── and
    │   ├── folder
    │   └── nesting.
    └── You can even/
        └── use/
            ├── markdown
            └── bullets!
```

## 주요 기능

- **들여쓰기 자동 인식** — 탭·스페이스·혼합 모두 지원. 선행 공백 길이를 스택 기반 파서로 분석해서 일관된 들여쓰기라면 어떤 스타일이든 동작합니다.
- **글머리표 자동 제거** — `-`, `*`, `+`, `•` 같은 마커가 있어도 자동으로 떼어내서 Markdown 스타일 아웃라인을 그대로 붙여넣을 수 있습니다.
- **폴더 표시** — 자식이 있는 노드 끝에 자동으로 `/`가 붙습니다.
- **멀티 루트 지원** — 최상위 항목을 여러 개 붙여넣으면 각각 독립된 트리로 출력됩니다.
- **실시간 미리보기** — 타이핑하는 즉시 결과가 갱신됩니다.

## 설치

### `.nupkg` 파일에서 설치

1. 최신 `DevToysTreeViewExtension.<version>.nupkg`를 다운로드합니다.
2. DevToys → **Settings → Manage Extensions → Install** 을 엽니다.
3. 받은 `.nupkg` 파일을 선택합니다.
4. **Converters** 그룹에 **Tree View**가 추가됩니다.

## 소스에서 빌드

요구사항: .NET 8 SDK 이상.

```powershell
git clone https://github.com/<your-org>/DevToysTreeViewExtension.git
cd DevToysTreeViewExtension
dotnet build -c Release
```

빌드가 끝나면 `nupkg/DevToysTreeViewExtension.<version>.nupkg`가 생성됩니다 (출력 경로는 csproj의 `<PackageOutputPath>`로 지정). 위 설치 단계를 따라 DevToys에 설치하면 됩니다.

## 프로젝트 구조

```
DevToysTreeViewExtension/
├── DevToysTreeViewExtension.csproj   # net8.0, DevToys 플러그인으로 패키징
├── TreeViewGuiTool.cs                # IGuiTool — 좌우 분할 UI
├── TreeViewConverter.cs              # 변환 로직 (스택 기반)
├── MyResourceAssemblyIdentifier.cs   # 리소스용 MEF 진입점
├── Strings.resx / Strings.Designer.cs # 다국어화 가능한 UI 문자열
└── README.md                         # NuGet 패키지 README
```

## 동작 원리

1. 입력 텍스트를 라인 단위로 자르고 공백 줄은 건너뜁니다.
2. 각 라인의 선행 공백 글자 수를 깊이(depth)로 사용합니다.
3. `(depth, node)` 스택으로 현재까지의 조상 체인을 추적합니다. 새 라인이 들어오면 스택의 top 깊이가 현재 라인보다 작아질 때까지 pop — 그 결과가 부모 노드가 되고, 새 노드를 push합니다.
4. 파싱이 끝나면 각 루트 노드는 커넥터 없이 라벨만 출력하고, 그 자식들은 재귀적으로 `├── ` / `└── ` 커넥터와 `│   ` / `    ` 들여쓰기를 적용해 그립니다.

자세한 내용은 [TreeViewConverter.cs](DevToysTreeViewExtension/TreeViewConverter.cs)를 참고하세요.

## 라이선스

미정.
