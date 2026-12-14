#!/usr/bin/env bash
# Проверка всех ветвей UC-11 «Оценить работу» на запущенном Backend API.
# Запуск API:  cd src && dotnet run --project LiveryGenerator.Api --launch-profile InMemory
# Затем:       bash scripts/smoke-test.sh
set -u
BASE=${BASE:-http://localhost:5080}/api/catalog/works

MAXIM=11111111-1111-1111-1111-111111111111
ALEXEY=22222222-2222-2222-2222-222222222222
SAKURA=aaaaaaaa-0000-0000-0000-000000000001      # работа Максима, уже в топ-100
DRIFT_KING=aaaaaaaa-0000-0000-0000-000000000002  # работа Алексея, оценок нет
DRAFT=aaaaaaaa-0000-0000-0000-000000000003       # приватный проект Максима
HIDDEN=aaaaaaaa-0000-0000-0000-000000000004      # работа скрыта модератором

rate() { # rate <заголовок> <работа> <пользователь|-> <оценка>
  echo "### $1"
  local auth=()
  [ "$3" != "-" ] && auth=(-H "X-Dev-User-Id: $3")
  curl -s -w "\nHTTP %{http_code}\n\n" -X POST "$BASE/$2/ratings" \
       "${auth[@]}" -H "Content-Type: application/json" -d "{\"score\":$4}"
}

rate "1. Максим оценивает свою работу → 403"                       "$SAKURA"     "$MAXIM"  5
rate "2. Алексей оценивает «Сакуру» на 4 → 200, событие не нужно"  "$SAKURA"     "$ALEXEY" 4
rate "3. Алексей оценивает «Сакуру» повторно → 409"                "$SAKURA"     "$ALEXEY" 5
rate "4. Максим оценивает «Drift King» на 5 → 200 + WorkEnteredTop100" "$DRIFT_KING" "$MAXIM" 5
rate "5. Приватный проект → 404"                                   "$DRAFT"      "$ALEXEY" 3
rate "6. Скрытая модератором работа → 404"                         "$HIDDEN"     "$MAXIM"  3
rate "7. Оценка 7 → 400"                                           "$DRIFT_KING" "$ALEXEY" 7
rate "8. Без входа в аккаунт → 401"                                "$DRIFT_KING" "-"       4
