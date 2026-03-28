#!/usr/bin/env bash
echo "region: ${AWS_REGION}"
echo "Linux Amazon 2 Kernel 5"
aws ec2 describe-images --region ${AWS_REGION} --owners 'amazon' --filters 'Name=name,Values=amzn2-ami-kernel-5*' 'Name=state,Values=available' --output json | jq -r '.Images | sort_by(.CreationDate) | last(.[]).ImageId'
echo "Linux Amazon 2 Kernel 4"
aws ec2 describe-images --region ${AWS_REGION} --owners 'amazon' --filters 'Name=name,Values=amzn2-ami-hvm-2*' 'Name=state,Values=available' --output json | jq -r '.Images | sort_by(.CreationDate) | last(.[]).ImageId'
echo "Windows 2016 Base"
aws ec2 describe-images --region ${AWS_REGION} --owners 'amazon' --filters "Name=name,Values=Windows_Server-2016-English-Full-Base-*" 'Name=state,Values=available' --output json | jq -r '.Images | sort_by(.CreationDate) | last(.[]).ImageId'
