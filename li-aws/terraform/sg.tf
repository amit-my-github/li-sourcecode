# EXTERNAL LB
module "sg_alb" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_ALB"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-EDG1-ALB-EXT")
    description = "Securitygroup for Application LB"
    Environment = var.env.names.full
  }
}

# INTERNAL LB
module "sg_alb_int" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_ALB_INT"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-ALB-INT")
    description = "Securitygroup for Internal Application LB"
    Environment = var.env.names.full
  }
}
# NETWORK LB
module "sg_nlb" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_NLB"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-NLB")
    description = "Securitygroup for Network Load Balancer"
    Environment = var.env.names.full
  }
}
# ELASTICACHE
module "sg_elasticache" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_ELASTICACHE"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-ELASTICACHE")
    description = "Securitygroup for Elasticache"
    Environment = var.env.names.full
  }
}
# # IIS
# module "sg_www_iis" {
#   source = "../modules/security-groups"

#   security_group = {
#     vpc_id      = var.env.vpc_id
#     name        = "SG_WWW_IIS"
#     tag_name    = "AIENE-D005-B255-NSG-${var.env.names.short}1-DMZ1-IIS"
#     description = "IIS ports"
#     Environment = var.env.names.full
#   }
# }
# SOLR
module "sg_solr" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_SOLR"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-SOLR")
    description = "Solr ports"
    Environment = var.env.names.full
  }
}
# ZK
module "sg_zk" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_ZK"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}-BKE1-ZK")
    description = "ZooKeeper, ports 2181,8080"
    Environment = var.env.names.full
  }
}
# FE APP
module "sg_fe_app" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_FE_APP"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-APPSRV")
    description = "FE APPSERVER"
    Environment = var.env.names.full
  }
}
# FE WWW
module "sg_fe_www" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_FE_WWW"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-DMZ1-FE-WWW")
    description = "SG: Frontend Webserver"
    Environment = var.env.names.full
  }
}
# SSH
module "sg_linux" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_LINUX"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-LINUX-SSH")
    description = "SG: Linux server, ssh"
    Environment = var.env.names.full
  }
}
# EFS
module "sg_efs" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_EFS"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-EFS")
    description = "SG: EFS"
    Environment = var.env.names.full
  }
}
# BE SERVER
module "sg_backend" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_BACKEND"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1")
    description = "SG: Backend application"
    Environment = var.env.names.full
  }
}
# WINDOWS
module "sg_windows" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_WINDOWS"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-DMZ1-WINDOWS-RDP")
    description = "SG: Windows servers, rdp, winrm"
    Environment = var.env.names.full
  }
}
# WORDPRESS
module "sg_wordpress" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_WORDPRESS"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-DMZ1-WORDPRESS")
    description = "SG: Wordpress"
    Environment = var.env.names.full
  }
}
# MYSQL
module "sg_mysql" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_MYSQL"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-MYSQL")
    description = "SG: MySQL"
    Environment = var.env.names.full
  }
}
# MSSQL
module "sg_mssql" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_MSSQL"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-MSSQL")
    description = "SG: for MSSQL"
    Environment = var.env.names.full
  }
}
# OWNCLOUD
module "sg_owncloud" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_OWNCLOUD"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-EDG1-OWNCLOUD")
    description = "SG: Owncloud"
    Environment = var.env.names.full
  }
}
# RABBIT MQ
module "sg_rabbit_mq" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_RABBIT_MQ"
    description = "Securitygroup for Internal Network RabbitMQ: ${var.env.names.full}"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-BKE1-RABBIT_MQ")
    Environment = var.env.names.full
  }

}
# PING FEDERATE
module "sg_ping_federate" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_PING_FEDERATE"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-DMZ-PING-FEDERATE")
    description = "SG: PING FEDERATE"
    Environment = var.env.names.full
  }
}
# EXTERNAL
module "sg_external" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_EXTERNAL_USERS"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.env.names.short}1-SG-EXTERNAL-USERS")
    description = "SG: FOR EXTERNAL USERS (ONEID TEAM)"
    Environment = var.env.names.full
  }
}
