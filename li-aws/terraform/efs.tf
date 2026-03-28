# EFS
module "li_efs" {
  source = "../modules/efs"
  efs = {
    creation_token                  = "li-efs"
    performance_mode                = "generalPurpose"
    throughput_mode                 = "provisioned"
    encrypted                       = true
    provisioned_throughput_in_mibps = "100"
    # root_directory   = "/"
  }
  env             = var.env.names
  security_groups = module.sg_efs.id
  subnet_id       = var.env.subnets.bke
}
