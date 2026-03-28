#/usr/bin/env bash

ansible-inventory --list| jq -r '._meta.hostvars | to_entries[] | "\(.value.ansible_host)\t\(.value.tags.li_hostname)"' | sort -k2