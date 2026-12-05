<!-- GENERATED from capstone/OrderFlow/docs/business-rules.md + 테스트 태그 — 직접 수정 금지 -->
# OrderFlow 테스트 전략: 규칙 → 테스트

| 규칙 | 장 | 내용 | 테스트 |
|---|---|---|---|
| BR-001 | C31 | 금액은 통화와 소수 둘째 자리까지의 값으로 이루어지며, 통화가 다른 금액끼리는 더할 수 없다. | `ValueObjectTests.Money_adds_only_within_one_currency`<br>`ValueObjectTests.Money_has_at_most_two_decimal_places` |
| BR-002 | C31 | 표현이 달라도 값이 같은 금액(1.0과 1.00)은 같은 금액이다. | `ValueObjectTests.Same_value_in_another_scale_is_the_same_money` |
| BR-003 | C31 | 수량은 1 이상 999 이하의 정수다. | `ValueObjectTests.Quantity_is_between_1_and_999` |
| BR-004 | C31 | SKU는 대문자 영문과 숫자로 된 8자리 코드이며 대소문자를 구분하지 않고 비교한다. | `ValueObjectTests.Sku_is_8_ascii_letters_or_digits_compared_ignoring_case` |
| BR-010 | C31 | 주문 소계는 모든 주문 라인의 단가 × 수량의 합이다. | `PricingTests.Subtotal_matches_an_integer_cent_oracle` |
| BR-011 | C31 | 할인 금액은 소계를 넘을 수 없다. | `PricingTests.Discount_never_exceeds_the_subtotal` |
| BR-012 | C31 | 주문 할인은 라인 금액에 비례해 배분하고, 배분 합계는 할인 금액과 정확히 같다. | `AllocationTests.Allocation_sums_to_the_discount_and_follows_line_amounts` |
| BR-013 | C31 | 라인 순서가 바뀌어도 주문 합계와 라인별 배분 결과는 같다. | `PricingTests.Line_order_does_not_change_the_quote` |
| BR-014 | C31 | 세금은 할인 후 금액에 세율을 곱해 소수 둘째 자리까지 은행가 반올림한다. | `AllocationTests.Tax_uses_bankers_rounding_at_the_cent` |
| BR-015 | C31 | 주문 합계는 소계 - 할인 + 세금이며 0 이상이다. | `PricingTests.Total_is_subtotal_minus_discount_plus_tax_and_not_negative` |
| BR-020 | C32 | 예약 수량의 합은 재고 수량을 넘을 수 없다. | `InventoryModelTests.Reservations_follow_the_model` |
| BR-021 | C32 | 예약을 취소하면 그 수량만큼 다시 예약할 수 있다. | `InventoryModelTests.Cancelled_quantity_can_be_reserved_again` |
| BR-022 | C32 | 동시에 들어온 예약 요청의 결과는 같은 요청을 어떤 순서로 하나씩 처리한 결과와 같다. | `InventoryParallelTests.Concurrent_reservations_are_linearizable` |
| BR-030 | C32 | 저장한 주문을 다시 읽으면 금액, 수량, 시각이 저장 전과 같다. | `PersistenceRoundTripTests.Json_round_trip_keeps_amounts_quantities_and_time`<br>`PersistenceRoundTripTests.Sqlite_round_trip_keeps_amounts_quantities_and_time` |
| BR-031 | C32 | 같은 주문 ID로 동시에 들어온 조회가 여러 개여도 저장소 호출은 모두 합쳐 한 번이다. | `SingleFlightTests.Concurrent_reads_of_one_order_call_the_store_once` |
| BR-040 | C33 | 주문은 생성됨 상태에서 시작한다. | `LifecycleSpecTests.New_orders_start_created` |
| BR-041 | C33 | 결제는 생성된 주문에만 할 수 있다. | `LifecycleSpecTests.Lifecycle_rules_hold_in_every_reachable_state` |
| BR-042 | C33 | 출고는 결제가 끝난 주문만 할 수 있다. | `LifecycleSpecTests.Lifecycle_rules_hold_in_every_reachable_state` |
| BR-043 | C33 | 출고된 주문은 취소할 수 없다. | `LifecycleSpecTests.Lifecycle_rules_hold_in_every_reachable_state` |
| BR-044 | C33 | 환불은 결제 후 취소된 주문에만 한 번 할 수 있다. | `LifecycleSpecTests.Lifecycle_rules_hold_in_every_reachable_state` |
| BR-045 | C33 | 결제 요청이 오면 주문은 결국 결제됨 또는 결제 실패 상태가 된다. | `LifecycleSpecTests.Lifecycle_rules_hold_in_every_reachable_state` |
| BR-046 | C33 | 완료되거나 환불된 주문은 더 이상 상태가 바뀌지 않는다. | `LifecycleSpecTests.Lifecycle_rules_hold_in_every_reachable_state` |
| BR-050 | C34 | API는 같은 멱등 키로 다시 보낸 주문 생성 요청에 처음 응답과 같은 주문을 돌려준다. | `OrderApiTests.Same_idempotency_key_returns_the_first_order` |
| BR-051 | C34 | API는 잘못된 요청에 400 응답과 문제 필드 목록을 돌려준다. | `OrderApiTests.Invalid_requests_list_every_broken_field` |
| BR-052 | C34 | 주문 조회 응답의 JSON을 생성 요청으로 다시 보내면 API는 같은 주문을 만든다. | `OrderApiTests.Fetched_order_json_recreates_the_same_order` |
| BR-053 | C34 | 가격 계산 시간은 최악의 경우에도 주문 라인 수에 선형 이하로 늘어난다. | `AllocationWorkTests.Allocation_stays_linear_on_the_worst_order`<br>`AllocationWorkTests.Allocation_work_grows_at_most_linearly`<br>`AllocationWorkTests.Median_of_medians_leaves_enough_on_each_side`<br>`AllocationWorkTests.Sorting_breaks_the_linear_bound` |
