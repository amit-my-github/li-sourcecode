# output "vpc" {
#   value = aws_vpc.vpc.id
# }
# output sn_private {
#   value = module.subnets.sn_private.*.id
# }
# output sn_public {
#   value = module.subnets.sn_public.*.id
# }
# output bitbucket {
#   value = tls_private_key.bitbucket_key.public_key_openssh
# }
# output public_zone_id {
#   value = module.route53_zone.id
# }
# output s3_front_end {
#   value = aws_s3_bucket.front_end.bucket
# }
# output "ses_smtp" {
#   value = aws_iam_user.ses_smtp
# }
# output "aws_iam_smtp_password_v4" {
#   value = aws_iam_access_key.ses_smtp.ses_smtp_password_v4
# }
# output "ses_smtp_password" {
#   value = aws_ssm_parameter.ses_smtp_password
# }
# output "ses_smtp_user" {
#   value = aws_iam_access_key.ses_smtp.user
# }
# output "packer_security_group_id" {
#   value = module.bastion.packer_security_group_id
# }
