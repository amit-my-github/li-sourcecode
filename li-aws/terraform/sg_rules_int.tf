# HTTP
module "sg_alb_int_http" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 80
    to_port           = 80
    cidr_blocks       = concat(var.env.cidr_blocks.gbs_allowed, var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_alb_int.id
    description       = "Allow HTTP"
  }
}
# HTTPS
module "sg_alb_int_https" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 443
    to_port           = 443
    cidr_blocks       = concat(var.env.cidr_blocks.gbs_allowed, var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke, var.env.cidr_blocks.external)
    security_group_id = module.sg_alb_int.id
    description       = "Allow HTTPS"
  }
}
# ELASTICACHE
module "sg_rule_elasticache" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 11211
    to_port           = 11211
    cidr_blocks       = var.env.cidr_blocks.bke
    security_group_id = module.sg_elasticache.id
    description       = "Allow ELASTICACHE, protocoal: tcp, port: 11211"
  }
}
# SSH
module "sg_rule_ssh" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 22
    to_port           = 22
    cidr_blocks       = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.cyber_ark)
    security_group_id = module.sg_linux.id
    description       = "Allow SSH, protocol: tcp, port: 22"
  }
}
# KARAF
module "sg_rule_karaf" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 8181
    to_port           = 8181
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke, var.env.cidr_blocks.gbs_allowed)
    security_group_id = module.sg_backend.id
    description       = "Allow KARAF, protocol: tcp, port: 8181"
  }
}
# SOLR
module "sg_rule_solr" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 8983
    to_port           = 8983
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke, var.env.cidr_blocks.gbs_allowed)
    security_group_id = module.sg_solr.id
    description       = "Allow SOLR, protocol: tcp, port: 8983"
  }
}
# EFS
module "sg_rule_nfs" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 2049
    to_port           = 2049
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_efs.id
    description       = "Allow EFS, protocol: tcp, port: 2049"
  }
}
# WINDOWS
module "sg_rule_rdp" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 3389
    to_port           = 3389
    cidr_blocks       = var.env.cidr_blocks.gbs_allowed
    security_group_id = module.sg_windows.id
    description       = "Allow RDP, protocol: tcp, port: 3389"
  }
}
module "sg_rule_winrm" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 5986
    to_port           = 5986
    cidr_blocks       = var.env.cidr_blocks.bke
    security_group_id = module.sg_windows.id
    description       = "Allow WINRM, protocol: TCP, port: 5986"
  }
}
# FE APP 9901
module "sg_rule_wcf" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 9901
    to_port           = 9901
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_fe_app.id
    description       = "Allow WCF, protocol: tcp, port: 9901"
  }
}
# FE APP 9100
module "sg_rule_api" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 9100
    to_port           = 9100
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_fe_app.id
    description       = "Allow API, protocol: tcp, port: 9100"
  }
}
# FE APP 9900
module "sg_rule_services" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 9900
    to_port           = 9900
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_fe_app.id
    description       = "Allow LI SERVICES, protocol: tcp, port: 9900"
  }
}
# MYSQL
module "sg_rule_mysql" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 3306
    to_port           = 3306
    cidr_blocks       = concat(var.env.cidr_blocks.gbs_allowed, var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_mysql.id
    description       = "Allow MYSQL, protocol: tcp, port: 3306"
  }
}
# MSSQL
module "sg_rule_mssql" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 1433
    to_port           = 1433
    cidr_blocks       = concat(var.env.cidr_blocks.gbs_allowed, var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_mssql.id
    description       = "Allow MSSQL, protocol: tcp, port 1433, subnets: bke,dmz"
  }
}
# ICMP
module "sg_rule_icmp" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "ICMP"
    from_port         = 8
    to_port           = 0
    cidr_blocks       = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_linux.id
    description       = "Allow ICMP (ping) from BKE and DMZ"
  }
}
# OWNCLOUD
module "sg_rule_owncloud" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 80
    to_port           = 80
    cidr_blocks       = concat(var.env.cidr_blocks.edg, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_owncloud.id
    description       = "Allow HTTP"
  }
}
# FE WWW 81
module "sg_rule_www" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 81
    to_port           = 81
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke, var.env.cidr_blocks.edg)
    security_group_id = module.sg_fe_www.id
    description       = "Allow HTTP for WWW, protocol: tcp, port: 81"
  }
}
# FE WWW 82
module "sg_rule_www_api" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 82
    to_port           = 82
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke, var.env.cidr_blocks.edg)
    security_group_id = module.sg_fe_www.id
    description       = "Allow HTTP for API, protocol: tcp, port: 82"
  }
}
# RABBIT MQ 5671
module "sg_rule_rabbit_mq_5671" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 5671
    to_port           = 5671
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_rabbit_mq.id
    description       = "Allow RabbitMQ, protocol: tcp, port: 5671"
  }
}
# RABBIT MQ 443 for console access
module "sg_rule_rabbit_mq_443" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 443
    to_port           = 443
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_rabbit_mq.id
    description       = "Allow RabbitMQ Console access, protocol: tcp, port: 443"
  }
}
# HTTPS
module "sgr_alb_int_https_external" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 443
    to_port           = 443
    cidr_blocks       = concat(var.env.cidr_blocks.external)
    security_group_id = module.sg_external.id
    description       = "Allow HTTPS for External users"
  }
}
# CYBERARK
module "sg_rule_smb" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 135
    to_port           = 139
    cidr_blocks       = var.env.cidr_blocks.gbs_allowed
    security_group_id = module.sg_windows.id
    description       = "Allow SMB, protocol: tcp, port: 135-139"
  }
}
# module "sg_rule_smb_139" {
#   source = "../modules/security-groups/rule"
#   rule = {
#     type              = "ingress"
#     protocol          = "TCP"
#     from_port         = 139
#     to_port           = 139
#     cidr_blocks       = var.env.cidr_blocks.gbs_allowed
#     security_group_id = module.sg_windows.id
#     description       = "Allow SMB, protocol: tcp, port: 139"
#   }
# }
module "sg_rule_smb_445" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 445
    to_port           = 445
    cidr_blocks       = var.env.cidr_blocks.cyber_ark
    security_group_id = module.sg_windows.id
    description       = "Allow SMB, protocol: tcp, port: 445"
  }
}
# ZOOKEEPER
module "sg_rule_zk_gui_8080" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 8080
    to_port           = 8080
    cidr_blocks       = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_zk.id
    description       = "TCP: Allow ZK GUI 8080"
  }
}

module "sg_rule_zk_2181" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 2181
    to_port           = 2181
    cidr_blocks       = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_zk.id
    description       = "Allow ZK port 2181 for private networks"
  }
}

module "sg_rule_zk_2888" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 2888
    to_port           = 2888
    cidr_blocks       = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_zk.id
    description       = "Allow ZK port 2888 for private networks"
  }
}

module "sg_rule_zk_3888" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 3888
    to_port           = 3888
    cidr_blocks       = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.dmz)
    security_group_id = module.sg_zk.id
    description       = "Allow ZK port 3888 for private networks"
  }
}
