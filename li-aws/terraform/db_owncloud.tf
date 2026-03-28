# DATABASES
module "db_owncloud" {
  source   = "../modules/aurora"
  database = var.env.databases.db_owncloud

  db_env = {
    cidr_blocks            = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.edg)
    db_subnets             = local.owncloud.db_subnets
    names                  = var.env.names
    vpc_id                 = var.env.vpc_id
    vpc_security_group_ids = [module.sg_mysql.id]

    timeouts = {
      create = "2h"
      update = "90m"
      delete = "2h"
    }

  }
}
