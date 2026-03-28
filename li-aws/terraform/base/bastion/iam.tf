# BASTION
resource "aws_iam_role" "bastion" {
  name               = upper("LI-BASTION-${var.instance.env.names.short}")
  description        = "IAM Role for LI-BASTION"
  assume_role_policy = <<EOF
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Action": "sts:AssumeRole",
      "Principal": {
        "Service": "ec2.amazonaws.com"
      },
      "Effect": "Allow",
      "Sid": ""
    }
  ]
}
EOF

  tags = {
    tag-key     = upper("LI-BASTION-${var.instance.env.names.short}")
    Environment = var.instance.env.names.full
  }
}

resource "aws_iam_instance_profile" "bastion" {
  name = aws_iam_role.bastion.name
  role = aws_iam_role.bastion.name
}

resource "aws_iam_policy" "bastion_ec2" {
  name        = upper("LI-BASTION-EC2-${var.instance.env.names.short}")
  path        = "/"
  description = "LI Bastion Policy enables the use of Terraform and Packer"

  policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement": [
        {
            "Sid": "BASTION",
            "Effect": "Allow",
            "Action": [
                "acm:AddTagsToCertificate",
                "acm:DeleteCertificate",
                "acm:DescribeCertificate",
                "acm:GetCertificate",
                "acm:ListTagsForCertificate",
                "acm:RequestCertificate",
                "autoscaling:DescribeAutoScalingGroups",
                "autoscaling:DescribeLaunchConfigurations",
                "dynamodb:CreateTable",
                "dynamodb:DeleteItem",
                "dynamodb:Describe*",
                "dynamodb:GetItem",
                "dynamodb:ListTagsOfResource",
                "dynamodb:PutItem",
                "dynamodb:TagResource",
                "ec2:*Subnet",
                "ec2:AssociateClientVpnTargetNetwork",
                "ec2:AssociateDhcpOptions",
                "ec2:AssociateIamInstanceProfile",
                "ec2:AttachVolume",
                "ec2:AuthorizeSecurityGroupEgress",
                "ec2:AuthorizeSecurityGroupIngress",
                "ec2:CopyImage",
                "ec2:CreateClientVpnEndpoint",
                "ec2:CreateDhcpOptions",
                "ec2:CreateImage",
                "ec2:CreateKeyPair",
                "ec2:CreateNetworkInterface",
                "ec2:CreateSecurityGroup",
                "ec2:CreateSnapshot",
                "ec2:CreateTags",
                "ec2:CreateVolume",
                "ec2:DeleteClientVpnEndpoint",
                "ec2:DeleteDhcpOptions",
                "ec2:DeleteKeyPair",
                "ec2:DeleteNatGateway",
                "ec2:DeleteNetworkInterface",
                "ec2:DeleteRoute",
                "ec2:DeleteSecurityGroup",
                "ec2:DeleteSnapshot",
                "ec2:DeleteTags",
                "ec2:DeleteVolume",
                "ec2:DeregisterImage",
                "ec2:Describe*",
                "ec2:DetachNetworkInterface",
                "ec2:DetachVolume",
                "ec2:DisassociateClientVpnTargetNetwork",
                "ec2:GetPasswordData",
                "ec2:ImportKeyPair",
                "ec2:ModifyClientVpnEndpoint",
                "ec2:ModifyImageAttribute",
                "ec2:ModifyInstanceAttribute",
                "ec2:ModifyNetworkInterfaceAttribute",
                "ec2:ModifySnapshotAttribute",
                "ec2:ModifyVolume",
                "ec2:ModifyVpcAttribute",
                "ec2:MonitorInstances",
                "ec2:RebootInstances",
                "ec2:RegisterImage",
                "ec2:ReplaceIamInstanceProfileAssociation",
                "ec2:RevokeSecurityGroupEgress",
                "ec2:RevokeSecurityGroupIngress",
                "ec2:RunInstances",
                "ec2:StartInstances",
                "ec2:StopInstances",
                "ec2:TerminateInstances",
                "ec2:UpdateSecurityGroupRuleDescriptionsIngress",
                "ec2messages:GetMessages",
                "elasticache:CreateCacheCluster",
                "elasticache:CreateCacheParameterGroup",
                "elasticache:CreateCacheSubnetGroup",
                "elasticache:DeleteCacheCluster",
                "elasticache:DeleteCacheParameterGroup",
                "elasticache:DeleteCacheSubnetGroup",
                "elasticache:DescribeCacheClusters",
                "elasticache:DescribeCacheParameterGroups",
                "elasticache:DescribeCacheParameters",
                "elasticache:DescribeCacheSubnetGroups",
                "elasticache:ListTagsForResource",
                "elasticache:ModifyCacheCluster",
                "elasticache:ModifyCacheCluster",
                "elasticache:ModifyCacheParameterGroup",
                "elasticfilesystem:CreateAccessPoint",
                "elasticfilesystem:CreateFileSystem",
                "elasticfilesystem:CreateMountTarget",
                "elasticfilesystem:CreateTags",
                "elasticfilesystem:DeleteFileSystem",
                "elasticfilesystem:DeleteMountTarget",
                "elasticfilesystem:DeleteTags",
                "elasticfilesystem:Describe*",
                "elasticfilesystem:ModifyMountTargetSecurityGroups",
                "elasticfilesystem:UpdateFileSystem",
                "elasticloadbalancing:AddListenerCertificates",
                "elasticloadbalancing:AddTags",
                "elasticloadbalancing:CreateListener",
                "elasticloadbalancing:CreateLoadBalancer",
                "elasticloadbalancing:CreateRule",
                "elasticloadbalancing:CreateTargetGroup",
                "elasticloadbalancing:DeleteListener",
                "elasticloadbalancing:DeleteLoadBalancer",
                "elasticloadbalancing:DeleteRule",
                "elasticloadbalancing:DeleteTargetGroup",
                "elasticloadbalancing:DeregisterTargets",
                "elasticloadbalancing:Describe*",
                "elasticloadbalancing:Modify*",
                "elasticloadbalancing:RegisterTargets",
                "elasticloadbalancing:RemoveListenerCertificates",
                "elasticloadbalancing:RemoveTags",
                "elasticloadbalancing:SetRulePriorities",
                "elasticloadbalancing:SetSecurityGroups",
                "elasticloadbalancing:SetSubnets",
                "lambda:AddPermission",
                "lambda:CreateFunction",
                "lambda:DeleteFunction",
                "lambda:GetFunction",
                "lambda:GetPolicy",
                "lambda:ListVersionsByFunction",
                "lambda:RemovePermission",
                "lambda:UpdateFunctionConfiguration",
                "rds:AddTagsToResource",
                "rds:CreateDBInstance",
                "rds:CreateDBParameterGroup",
                "rds:CreateDBSubnetGroup",
                "rds:CreateOptionGroup",
                "rds:DeleteDBInstance",
                "rds:DeleteDBParameterGroup",
                "rds:DeleteDBSubnetGroup",
                "rds:DeleteOptionGroup",
                "rds:Describe*",
                "rds:ListTagsForResource",
                "rds:ModifyDBInstance",
                "rds:ModifyDBParameterGroup",
                "rds:ModifyDBSubnetGroup",
                "rds:ModifyOptionGroup",
                "rds:RemoveTagsFromResource",
                "SNS:CreateTopic",
                "SNS:DeleteTopic",
                "SNS:GetSubscriptionAttributes",
                "SNS:GetTopicAttributes",
                "SNS:ListTagsForResource",
                "SNS:ListTopics",
                "SNS:Subscribe",
                "SNS:Unsubscribe",
                "sqs:ListQueues",
                "ssm:AddTagsToResource",
                "ssm:DeleteParameter",
                "ssm:DeleteParameters",
                "ssm:DescribeParameters",
                "ssm:GetParameter",
                "ssm:GetParameterHistory",
                "ssm:GetParameters",
                "ssm:GetParametersByPath",
                "ssm:ListAssociations",
                "ssm:ListInstanceAssociations",
                "ssm:ListTagsForResource",
                "ssm:PutParameter",
                "ssm:RemoveTagsFromResource",
                "ssm:UpdateInstanceInformation"
            ],
            "Resource": [
              "*"
            ]
        }
    ]
}
EOF
}
#
resource "aws_iam_role_policy_attachment" "bastion" {
  role       = aws_iam_role.bastion.name
  policy_arn = aws_iam_policy.bastion_ec2.arn
}
# BASTION IAM
resource "aws_iam_policy" "bastion_iam" {
  name        = upper("LI-BASTION-IAM-${var.instance.env.names.short}")
  path        = "/"
  description = "LI Bastion IAM Policy"

  policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement": [
        {
          "Sid": "IAM",
          "Effect": "Allow",
          "Action": [
            "iam:AddRoleToInstanceProfile",
            "iam:AttachRolePolicy",
            "iam:CreateAccessKey",
            "iam:CreateInstanceProfile",
            "iam:CreatePolicy",
            "iam:CreatePolicyVersion",
            "iam:CreateRole",
            "iam:CreateUser",
            "iam:DeleteInstanceProfile",
            "iam:DeletePolicy",
            "iam:DeletePolicyVersion",
            "iam:DeleteRole",
            "iam:DeleteRolePolicy",
            "iam:DetachRolePolicy",
            "iam:Get*",
            "iam:List*",
            "iam:PassRole",
            "iam:PutRolePolicy",
            "iam:PutUserPolicy",
            "iam:RemoveRoleFromInstanceProfile",
            "iam:TagRole",
            "iam:UntagRole",
            "iam:UpdateAssumeRolePolicy",
            "iam:UpdateRoleDescription"
          ],
          "Resource": [
            "arn:aws:iam::${var.instance.env.aws_account_id}:role/LI*",
            "arn:aws:iam::${var.instance.env.aws_account_id}:instance-profile/LI*",
            "arn:aws:iam::${var.instance.env.aws_account_id}:policy/LI*",
            "arn:aws:iam::${var.instance.env.aws_account_id}:user/*"
          ]
        },
        {
          "Sid": "IAMServicelinkedroles",
          "Effect": "Allow",
          "Action": [
            "iam:CreateServiceLinkedRole",
            "iam:DeleteServiceLinkedRole",
            "iam:GetServiceLinkedRoleDeletionStatus",
            "iam:PutRolePolicy"
          ],
          "Resource": [
            "arn:aws:iam::${var.instance.env.aws_account_id}:role/aws-service-role/elasticache.amazonaws.com/AWSServiceRoleForElastiCache",
            "arn:aws:iam::${var.instance.env.aws_account_id}:role/aws-service-role/elasticloadbalancing.amazonaws.com/AWSServiceRoleForElasticLoadBalancing",
            "arn:aws:iam::${var.instance.env.aws_account_id}:role/aws-service-role/rds.amazonaws.com/AWSServiceRoleForRDS"
            
          ]
        }
    ]
}
EOF
}
#
resource "aws_iam_role_policy_attachment" "bastion_iam" {
  role       = aws_iam_role.bastion.name
  policy_arn = aws_iam_policy.bastion_iam.arn
}
# BASTION ROUTE53
resource "aws_iam_policy" "bastion_route53" {
  name        = upper("LI-BASTION-ROUTE53-${var.instance.env.names.short}")
  path        = "/"
  description = "LI BASTION route53 policy"

  policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement": [
        {
            "Sid": "ROUTE53",
            "Effect": "Allow",
            "Action": [
                "route53:ChangeResourceRecordSets",
                "route53:ChangeTagsForResource",
                "route53:CreateHostedZone",
                "route53:DeleteHostedZone",
                "route53:Get*",
                "route53:List*",
                "route53:UpdateHostedZoneComment",
                "route53resolver:CreateResolverEndpoint",
                "route53resolver:CreateResolverRule",
                "route53resolver:DeleteResolverEndpoint",
                "route53resolver:AssociateResolverRule",
                "route53resolver:Get*",
                "route53resolver:List*"
            ],
            "Resource": [
              "*"
            ]
        }
    ]
}
EOF
}
#
resource "aws_iam_role_policy_attachment" "bastion_route53" {
  role       = aws_iam_role.bastion.name
  policy_arn = aws_iam_policy.bastion_route53.arn
}
# BASTION SES
resource "aws_iam_policy" "bastion_ses" {
  name        = upper("LI-BASTION-SES-${var.instance.env.names.short}")
  path        = "/"
  description = "LI BASTION SES policy"

  policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement": [
        {
            "Sid": "SES",
            "Effect": "Allow",
            "Action": [
                "ses:DeleteIdentity",
                "ses:DeleteSuppressedDestination",
                "ses:GetIdentityDkimAttributes",
                "ses:GetIdentityMailFromDomainAttributes",
                "ses:GetIdentityVerificationAttributes",
                "ses:ListSuppressedDestinations",
                "ses:SetIdentityMailFromDomain",
                "ses:VerifyDomainDkim",
                "ses:VerifyDomainIdentity"
            ],
            "Resource": [
              "*"
            ]
        }
    ]
}
EOF
}
#
resource "aws_iam_role_policy_attachment" "bastion_ses" {
  role       = aws_iam_role.bastion.name
  policy_arn = aws_iam_policy.bastion_ses.arn
}
# S3 ADMIN
resource "aws_iam_role_policy_attachment" "AmazonS3FullAccess" {
  role       = aws_iam_role.bastion.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonS3FullAccess"
}
# AMAZONSSMMANAGEDINSTANCECORE
resource "aws_iam_role_policy_attachment" "AmazonSSMManagedInstanceCore" {
  role       = aws_iam_role.bastion.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}
# AMAZONGLOBALACCELLERATOR
resource "aws_iam_role_policy_attachment" "GlobalAcceleratorFullAccess" {
  role       = aws_iam_role.bastion.name
  policy_arn = "arn:aws:iam::aws:policy/GlobalAcceleratorFullAccess"
}
