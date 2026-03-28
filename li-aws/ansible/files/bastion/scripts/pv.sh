#!/usr/bin/env bash
# VALIDATE PACKER JSON FILE
#
# GET NAME TO USE WITH PACKER
ANSIBLE_GROUPS="`echo ${PWD##*/}|tr '[:lower:]' '[:upper:]'`"
if [ -z $1 ];
then
  PACK_FILE="`echo ${PWD##*/}`.pkr.hcl"
else
  PACK_FILE=$1
fi
export AMI_NAME="${ANSIBLE_GROUPS}-`date +'%Y%m%d.%H%M'`"
# VALIDATE
echo "AMI_NAME                     : ${AMI_NAME}"
echo "AWS_ENV                      : ${AWS_ENV}"
echo "AWS_REGION                   : ${AWS_REGION}"
echo "BUILD_ENV                    : ${BUILD_ENV}"
echo "PACK_FILE                    : ${PACK_FILE}"
echo "PACKER_SG                    : ${PACKER_SECURITY_GROUP}"
echo "PACKER_SOURCE_AMI_LINUX_2    : ${PACKER_SOURCE_AMI_LINUX_2}"
echo "PACKER_SOURCE_AMI_LINUX_2022 : ${PACKER_SOURCE_AMI_LINUX_2022}"
echo "PACKER_SOURCE_AMI_LINUX_2023 : ${PACKER_SOURCE_AMI_LINUX_2023}"
echo "PACKER_SUBNET                : ${PACKER_SUBNET}"

if [ -f ${PACK_FILE} ];
then
  ANSIBLE_GROUPS="`echo ANSIBLE_GROUPS_${ANSIBLE_GROUPS}|sed 's/-/_/g'`"
  echo "ANSIBLE_GROUPS               : ${!ANSIBLE_GROUPS}"
  echo "PACKERFILE                   : ${PACK_FILE}"
  /usr/local/bin/packer validate ${PACK_FILE}
else
  echo "${PACK_FILE} not found!"
fi
