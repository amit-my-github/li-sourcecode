#!/usr/bin/env bash
# PACKER BUILD AMI
#
# GET FILENAME TO USE WITH PACKER
ANSIBLE_GROUPS="`echo ${PWD##*/}|tr '[:lower:]' '[:upper:]'`"
if [ -z $1 ];
then
  PACK_FILE="`echo ${PWD##*/}`.pkr.hcl"
else
  PACK_FILE=$1
fi
export AMI_NAME="${ANSIBLE_GROUPS}-`date +'%Y%m%d.%H%M'`"
# PACKER ENVIRONMENT
PACKER_LOG=0
PACKER_LOG_PATH="/var/tmp/packer_${PACK}.log"
# LOG TO FILE
exec &> >(tee -a "${PACKER_LOG_PATH}")
#
# START PACKER
ANSIBLE_GROUPS="`echo ANSIBLE_GROUPS_${ANSIBLE_GROUPS}|sed 's/-/_/g'`"
echo "AMI_NAME      : ${AMI_NAME}"
echo "AWS_ENV       : ${AWS_ENV}"
echo "AWS_REGION    : ${AWS_REGION}"
echo "BUILD_ENV     : ${BUILD_ENV}"
echo "GROUPS        : ${!ANSIBLE_GROUPS}"
echo "PACK_FILE     : ${PACK_FILE}"
echo "PACKER VERSION: `/usr/local/bin/packer --version`"

if [ "${1}" == "debug" ] || [ "${2}" == "debug" ];
then
  echo "AWS_POLL_DELAY_SECONDS=5 AWS_MAX_ATTEMPTS=300 AWS_TIMEOUT_SECONDS=300"
  AWS_TIMEOUT_SECONDS=300 AWS_POLL_DELAY_SECONDS=5 AWS_MAX_ATTEMPTS=300 PACKER_LOG=1 /usr/local/bin/packer build -on-error=ask -debug $3 ${PACK_FILE}
else
  /usr/local/bin/packer build -on-error=cleanup ${PACK_FILE}
fi
