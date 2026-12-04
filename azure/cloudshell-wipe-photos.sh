# =====================================================================================
# SideGigPh (Tarbaho): delete EVERY stored photo, for a clean start before launch, for Azure Cloud Shell.
# Goes with azure/wipe-user-data.sql (the database): run that first, then this.
#
# How: open https://shell.azure.com (Bash), paste this WHOLE file, press Enter.
# It first counts the files and asks you to type WIPE; anything else stops without deleting.
#
# What it deletes (storage account sidegigphbfb9):
#   - container "photos":       profile selfies and work photos ({id}.jpg)
#   - container "verification": badge proofs still waiting for a decision (private)
# The containers themselves stay, so uploads keep working at once.
# =====================================================================================

bash -s <<'SIDEGIGPH_WIPE_PHOTOS'
set -uo pipefail

STORAGE_ACCOUNT="sidegigphbfb9"   # the photo storage account (azure/cloudshell-setup.sh)
CONTAINERS=("photos" "verification")

fail() { printf '\n!! STOPPED: %s\n' "$1"; exit 1; }

az account show --query name -o tsv >/dev/null || fail "not signed in. Open https://shell.azure.com with the account that pays for Azure."
KEY="$(az storage account keys list --account-name "$STORAGE_ACCOUNT" --query '[0].value' -o tsv)" \
  || fail "can't read the storage account $STORAGE_ACCOUNT."

for container in "${CONTAINERS[@]}"; do
  count="$(az storage blob list --account-name "$STORAGE_ACCOUNT" --account-key "$KEY" --container-name "$container" \
    --num-results '*' --query 'length(@)' -o tsv 2>/dev/null || echo 0)"
  printf '%s: %s files\n' "$container" "$count"
done

printf '\nType WIPE to delete all of them: '
read -r answer </dev/tty
[ "$answer" = "WIPE" ] || fail "nothing deleted."

for container in "${CONTAINERS[@]}"; do
  az storage blob delete-batch --account-name "$STORAGE_ACCOUNT" --account-key "$KEY" --source "$container" -o none \
    && printf '%s: emptied\n' "$container" \
    || printf '!! %s: not emptied (does it exist?)\n' "$container"
done
SIDEGIGPH_WIPE_PHOTOS
