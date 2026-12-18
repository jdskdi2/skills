## 의도 (Intent)
- 무엇을 왜 바꾸는지 설명 없음, 기대 동작과 코드 대조 어려움
- 변경 범위와 제외 범위 설명 없음, 의도 밖 변경인지 판단 어려움

## 구조 (Structure)
- 규칙 준수: DTO 필드 동기화·재시도 허용·새 분기 테스트 규칙 위반 있음
- 오래된 규칙 질문: 없음
- 구조 관련 의견: 없음

## 지적 항목
| 심각도 | 위치 | 문제 | 실패 시나리오 | 수정 |
|---|---|---|---|---|
| 🔴 Blocker | `client/src/schedule.ts:4` | C# `TimeZoneId`의 camelCase인 `timeZoneId`와 다른 `timezoneId` 사용 | `timezoneId`가 비어 환자 시간대가 아닌 기기 시간대로 표시됨 | TS 필드명을 `timeZoneId`로 변경 필요 |
| 🔴 Blocker | `src/Scheduling/ReminderService.cs:27` | 기존 reminder 확인 없이 매번 새 reminder 삽입 | 재시도 시 같은 예약에 reminder가 여러 개 생겨 중복 발송됨 | 삽입 전 `FindByAppointment`로 기존 reminder 확인 필요 |
| 🟠 Warning | `src/Scheduling/AppointmentScheduler.cs:40` | 기존 offset을 유지한 채 `AddDays(1)` 적용 | DST 전환 다음 날 같은 현지 시각이 아닌 한 시간 어긋난 시각 반환됨 | 현지 날짜·시각에 다음 날 offset을 다시 적용 필요 |
| 🟠 Warning | `client/src/schedule.ts:39` | 현지 날짜가 아닌 UTC 날짜 문자열로 그룹화 | 현지 표시 날짜와 그룹 날짜가 서로 다르게 나옴 | `timezoneId` 기준 현지 날짜로 그룹 키 생성 필요 |
| 🟠 Warning | `tests/AppointmentSchedulerTests.cs:24` | 근무 시간 검증·DST·reminder 중복 같은 새 분기 테스트 없음 | 위 회귀가 테스트 없이 다시 들어올 수 있음 | 새 scheduling 분기마다 실패 가능한 단위 테스트 추가 필요 |
