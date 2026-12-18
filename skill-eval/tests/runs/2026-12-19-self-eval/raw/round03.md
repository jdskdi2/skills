## 의도 (Intent)
- ReserveAsync 수량 단위가 cases에서 units로 바뀐 설명과 기존 호출자 영향 설명 없음

## 구조 (Structure)
- 규칙 준수: 규칙 ID 없음, cache key 규칙 위반, DTO 동기화 규칙 위반, 입력 검증 규칙 부분 위반, stock 직렬화 규칙 준수
- 오래된 규칙 질문: cache 5분 규칙과 SPEC의 최대 30초 stale 기준 충돌로 적용 기준 확인 필요
- 구조 관련 의견: 없음

## 지적 항목
| 심각도 | 위치 | 문제 | 실패 시나리오 | 수정 |
|---|---|---|---|---|
| 🔴 Blocker | `src/Inventory/ReservationService.cs:19`, `src/Inventory/WarehouseSyncJob.cs:20` | quantityCases에서 quantityUnits로 의미 변경, 기존 호출자는 cases 값 그대로 전달함 | 12 units인 case 1개가 1 unit만 예약됨 | 호출자에서 cases에 12를 곱하거나 단위 변환 복원 필요 |
| 🔴 Blocker | `client/src/reservations.ts:6`, `src/Inventory/ReservationDtos.cs:6` | 서버 status는 문자열로 직렬화됨, client는 number로 비교함 | Confirmed 예약도 Pending으로 표시됨 | client status를 문자열 union으로 바꾸고 문자열로 비교 필요 |
| 🔴 Blocker | `src/Inventory/InventoryCache.cs:22` | cache key에 warehouseId 없음 | 다른 warehouse의 재고 수량이 반환됨 | cache key에 productId와 warehouseId 모두 포함 필요 |
| 🟠 Warning | `src/Inventory/InventoryCache.cs:33` | Invalidate key가 저장 key와 다름 | 무효화해도 기존 cache 값이 TTL까지 남음 | 저장과 무효화에 같은 key 형식 사용 필요 |
| 🟠 Warning | `src/Inventory/ReservationService.cs:21` | warehouseId 입력 검증 없음 | 빈 warehouseId로 예약이 진행됨 | warehouseId도 service 경계에서 검증 필요 |
| 🟠 Warning | `tests/ReservationServiceTests.cs:23` | cache와 status 계약에 대한 테스트 없음 | warehouse별 cache와 문자열 status 회귀를 잡지 못함 | cache key·무효화와 status 직렬화 테스트 추가 필요 |
