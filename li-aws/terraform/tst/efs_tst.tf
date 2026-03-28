resource "aws_efs_mount_target" "mount_target" {
  count = 2

  file_system_id  = module.li_efs.efs_id
  subnet_id       = var.env.subnets.bke[count.index]
  security_groups = [module.sg_efs.id]
}

resource "aws_efs_access_point" "access_point_contentrepos" {
  file_system_id = module.li_efs.efs_id
  root_directory {
    path = "/ContentRepos"
  }
}
