# resource "aws_iam_user" "example" {
#   name          = "jvanbezooijen"
#   path          = "/"
#   force_destroy = true
#   tags = {
#     Environment = var.env.names.full
#   }
# }

# resource "aws_iam_user_login_profile" "example" {
#   user    = aws_iam_user.example.name
#   pgp_key = "keybase:ndevreede"
# }

# resource "aws_iam_user_policy_attachment" "test-attach" {
#   user       = aws_iam_user.example.name
#   policy_arn = "arn:aws:iam::aws:policy/AdministratorAccess-AWSElasticBeanstalk"
# }

# output "password" {
#   value = aws_iam_user_login_profile.example.encrypted_password
# }
