
# GET PARAMETERS FROM STORE
data "aws_ssm_parameter" "wk_domain_password" {
  name = "/${var.env.names.short}/users/windows/domain/password"
}
data "aws_ssm_parameter" "wk_domain_user" {
  name = "/${var.env.names.short}/users/windows/domain/user"
}

# CREATE FSx

resource "aws_fsx_windows_file_system" "fsx" {
  #count=2

  storage_capacity    = 600
  subnet_ids          = ["subnet-02fff403ed379487e", "subnet-09b5b8a62d8d1df0c"]
  #subnet_ids          = ["${var.env.subnets.cre[count.index]}"]
  deployment_type     = "MULTI_AZ_1"
  preferred_subnet_id = var.env.subnets.cre[1]
  throughput_capacity = 64

  self_managed_active_directory {
    dns_ips     = ["10.223.10.196", "10.223.10.133"]
    domain_name = "wkrainier.com"
    password    = "data.aws_ssm_parameter.wk_domain_password"
    username    = "data.aws_ssm_parameter.wk_domain_user"
  }
}