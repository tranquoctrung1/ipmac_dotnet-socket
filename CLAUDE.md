## 하네스: Ipmac_dotNET (PMAC water/utility monitoring service)

**목표:** PMAC 바이너리 파일 파싱(.DAT/.IIF), SQL Server 데이터 적재, 타이머 기반 스레드 오케스트레이션 — 3개 전문 영역과 QA를 분리해 cross-boundary mismatch(파서↔모델↔DB↔호출부) 버그를 방지한다.

**트리거:** Ipmac_dotNET 관련 작업(채널/사이트 추가, 파일 파싱 수정, SQL 액션 수정, MainController 스레딩 수정, 통합 버그 디버깅) 요청 시 `ipmac-harness` 스킬을 사용하라. 단일 도메인 질문은 직접 응답 또는 해당 전문 에이전트만 호출 가능.

**변경 이력:**
| 날짜 | 변경 내용 | 대상 | 사유 |
|------|----------|------|------|
| 2026-06-24 | 초기 구성 (4 에이전트 + 5 스킬) | 전체 | 신규 하네스 구축 요청 |
| 2026-06-24 | File.Open 24곳 FileShare.ReadWrite로 수정 | PMACController.cs | logger 프로세스가 쓰는 동안 읽다가 "process cannot access file" 발생 |
| 2026-06-24 | insert 배치 connection 재사용 + 배치 실패 로깅 + IndexLogger 배치 산출 버그(나누어떨어질 때 마지막 1000행 누락) 수정 | InsertDataLoggerAction.cs, InsertDataLoggerController.cs, InsertIndexLoggerController.cs | 배치마다 재연결 오버헤드, 실패 batch 무시, count%1000==0일 때 데이터 누락 |
| 2026-06-24 | gap 복구 분기(firstTimePmac 시작점) dead code 수정 | GetDataLoggerAction.cs | currentTime<firstTimePmac else-if 조건이 항상 거짓이라 실행 불가능 — pmac 버퍼 롤오버 시 currentTime부터 무의미한 null-skip 루프 낭비 |
| 2026-06-24 | 동일한 dead-code 패턴 수정 (else-if pmacfirstTime 도달 불가) | GetDataIndexLoggerAction.cs | GetDataLoggerAction과 같은 구조적 버그가 index logger 쪽에도 중복 존재 |
| 2026-06-24 | strategy==10/currentTime 분기에서 lastTime을 interval stepping 대신 t_Data_Logger_ 실제 timestamp로 구동 | GetDataIndexLoggerAction.cs | 사용자 요청 — t_Data_Logger_에 있는 timestamp에 정확히 맞춰 index를 fill, 4분 비교/carry-forward 계산 로직은 그대로 유지 |
| 2026-06-24 | strategy==10/currentTime 없음(첫 실행) 분기도 동일하게 t_Data_Logger_ timestamp로 구동 | GetDataIndexLoggerAction.cs | 사용자 요청 — 두 분기 모두 동일 방식 적용 |
| 2026-06-24 | 프로젝트 전체 성능 최적화: PropertyInfo 캐싱(reflection), InsertDataComplexAction SQL을 StringBuilder+parameterized로 재작성(O(n²)+injection 제거), 배치 connection 재사용/배치 산출 버그 수정, GetComplexDataAction 중복 채널 조회 제거 + .Result 블로킹을 await로 전환 + GetIndexValueComplex 중복 호출(forward/reverse 각각) 1회로 통합 | GetSiteAction.cs, GetChannelAction.cs, InsertDataComplexAction.cs, InsertDataComplexController.cs, GetComplexDataAction.cs | 사용자 요청 "optimize code" 전체 프로젝트 범위 |
| 2026-06-24 | PMACController: Ftime/Ltime/Read/Lvalue/Fvalue/Factor가 .dat 헤더(Strategy/Year~Second/Rate/Range/Offset)를 각 helper 호출마다 따로 File.Open하던 것을 ReadHeader() 1회 호출로 통합 — Read() 기준 호출당 파일 열기 최대 ~11회 → 1회. 외부에서 쓰는 Year/Month/Strategy/Rate/Range/Offset 등 public getter는 동작/시그니처 그대로 유지 | PMACController.cs | 사용자 요청 — file-open cascade 최적화 |
