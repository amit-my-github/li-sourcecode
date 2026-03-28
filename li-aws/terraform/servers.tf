# BE: CONTENT MANAGER IDX
module "be_cm_idx" {
  source = "../servers/be-cm-idx"

  instance = {
    alb                    = module.alb_int
    be_cm_idx              = var.env.be_cm_idx
    count                  = var.env.be_cm_idx.number_of_instances
    env                    = var.env
    hostname               = var.env.be_cm_idx.hostname
    li_hostname            = "li-be-idx"
    listener_https         = module.alb_int_listener_https
    sg_alb                 = module.sg_alb_int
    target_group_arn       = module.alb_be_cm_idx.target_group_arn
    vpc_security_group_ids = [module.sg_linux.id, module.sg_backend.id]

    dns_zones = {
      private = var.env.zone_ids.private
      public  = var.env.zone_ids.public
    }

  }
}
# BE: CONTENT MANAGER VW
module "be_cm_vw" {
  source = "../servers/be-cm-vw"

  instance = {
    alb                    = module.alb_int
    be_cm_vw               = var.env.be_cm_vw
    count                  = var.env.be_cm_vw.number_of_instances
    env                    = var.env
    hostname               = var.env.be_cm_vw.hostname
    li_hostname            = "li-be-vw"
    listener_https         = module.alb_int_listener_https
    target_group_arn       = module.alb_be_cm_vw.target_group_arn
    vpc_security_group_ids = [module.sg_linux.id, module.sg_backend.id]

    dns_zones = {
      private = var.env.zone_ids.private
      public  = var.env.zone_ids.public
    }

  }
}
# BE: ZOOKEEPER
module "be_zk" {
  source = "../servers/be-zk"

  instance = {
    count                  = var.env.be_zk.number_of_instances
    hostname               = var.env.be_zk.hostname
    li_hostname            = "li-zk"
    be_zk                  = var.env.be_zk
    env                    = var.env
    vpc_security_group_ids = [module.sg_linux.id, module.sg_zk.id]

    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}
# BE: SOLR 8
module "be_solr" {
  source = "../servers/be-solr"

  instance = {
    count = var.env.be_solr.number_of_instances

    alb                    = module.alb_int
    be_solr                = var.env.be_solr
    env                    = var.env
    hostname               = var.env.be_solr.hostname
    li_hostname            = "li-solr"
    listener_http          = module.alb_int_listener_http
    listener_https         = module.alb_int_listener_https
    target_group_arn       = module.alb_be_solr.target_group_arn
    vpc_security_group_ids = [module.sg_alb_int.id, module.sg_linux.id, module.sg_solr.id]

    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}
# FE: CMS
module "fe_cms" {
  source = "../servers/fe-cms"

  instance = {
    count = var.env.fe_cms.number_of_instances

    alb                    = module.alb_int
    env                    = var.env
    fe_cms                 = var.env.fe_cms
    hostname               = var.env.fe_cms.hostname
    li_hostname            = "li-wp"
    listener_https         = module.alb_int_listener_https
    target_group_arn       = module.tg_fe_cms_http.target_group_arn
    vpc_security_group_ids = [module.sg_alb.id, module.sg_linux.id, module.sg_wordpress.id]


    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}
# FE: WWW
module "fe_www" {
  source = "../servers/fe-www"

  instance = {
    count = var.env.fe_www.number_of_instances

    alb                    = local.alb
    env                    = var.env
    fe_www                 = var.env.fe_www
    health_check_path_api  = "/health/getstatus"
    hostname               = var.env.fe_www.hostname
    li_hostname            = "li-www"
    listener_https         = local.alb_listener_https
    vpc_security_group_ids = [module.sg_windows.id, module.sg_fe_www.id]
    target_group_arn       = module.tg_fe_www_http.target_group_arn
    target_group_arn_api   = module.tg_fe_api_http.target_group_arn

    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}
# FE: APP
module "fe_app" {
  source = "../servers/fe-app"

  instance = {
    count = var.env.fe_app.number_of_instances

    alb                    = module.alb_int
    env                    = var.env
    fe_app                 = var.env.fe_app
    hostname               = var.env.fe_app.hostname
    li_hostname            = "li-app"
    sg_elasticache         = module.sg_elasticache.id
    vpc_security_group_ids = [module.sg_windows.id, module.sg_fe_app.id, module.sg_elasticache.id]

    dns_zones = {
      private = var.env.zone_ids.private
    }

    # NETWORK LB
    nlb = {
      dns  = module.nlb.dns_name
      arn  = module.nlb.arn
      name = "nlb"
    }
  }
}

# FE: OWNCLOUD
module "owncloud" {
  source = "../servers/owncloud"

  instance = {
    count = var.env.owncloud.number_of_instances

    alb                    = module.alb_int
    env                    = var.env
    li_hostname            = "li-owncloud"
    hostname               = var.env.owncloud.hostname
    owncloud               = var.env.owncloud
    target_group_arn       = module.tg_owncloud.target_group_arn
    vpc_security_group_ids = [module.sg_linux.id, module.sg_owncloud.id]

    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}
#
# PING FEDERATE NODES
module "ping_federate" {
  source = "../servers/ping_federate"

  instance = {

    alb                    = local.alb
    count                  = var.env.ping_federate.number_of_instances
    env                    = var.env
    hostname               = var.env.ping_federate.hostname
    li_hostname            = "li-pf"
    ping_federate          = var.env.ping_federate
    target_group_arn       = module.tg_ping_federate.target_group_arn
    target_group_port      = 9031
    vpc_security_group_ids = [module.sg_linux.id, module.sg_ping_federate.id]

    pf_tags = {
      pf_operational_mode = "engine"
    }

    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}
#
# PING FEDERATE CONSOLE
module "ping_federate_console" {
  source = "../servers/ping_federate"

  instance = {

    alb                    = module.alb_int
    count                  = var.env.ping_federate_console.number_of_instances
    env                    = var.env
    hostname               = var.env.ping_federate_console.hostname
    li_hostname            = "li-pf-console"
    ping_federate          = var.env.ping_federate_console
    target_group_arn       = module.tg_ping_federate_app.target_group_arn
    target_group_port      = 9999
    vpc_security_group_ids = [module.sg_linux.id, module.sg_ping_federate.id]

    pf_tags = {
      pf_operational_mode = "console"
    }

    dns_zones = {
      public  = var.env.zone_ids.public
      private = var.env.zone_ids.private
    }
  }
}


