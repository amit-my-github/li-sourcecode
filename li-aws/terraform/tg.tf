module "alb_default_target_group" {
  source = "../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-DEFAULT"
    port                 = 80
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 80
    health_check_path     = "/"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}

module "alb_int_default_target_group" {
  source = "../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-DEFAULT-INT"
    port                 = 80
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 80
    health_check_path     = "/"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}
# BE IDX
module "alb_be_cm_idx" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-BE-CM-IDX"
    port                 = 8181
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 8181
    health_check_path     = "/monitor"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}
# BE VW
module "alb_be_cm_vw" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-BE-VW"
    port                 = 8181
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 8181
    health_check_path     = "/monitor"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = false
      cookie_duration = 86400
    }
  }
}
# SOLR
module "alb_be_solr" {
  source = "../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-BE-SOLR"
    port                 = 8983
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 8983
    health_check_path     = "/solr/#/~collections/Legal"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = false
      cookie_duration = 86400
    }
  }
}
# OWNCLOUD
module "tg_owncloud" {
  source = "../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-OWNCLOUD"
    port                 = 80
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 80
    health_check_path     = "/status.php"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = false
      cookie_duration = 86400
    }
  }
}
# OWNCLOUD INT
module "tg_owncloud_int" {
  source = "../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-OWNCLOUD-INT"
    port                 = 80
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 80
    health_check_path     = "/status.php"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = false
      cookie_duration = 86400
    }
  }
}
# WWW
module "tg_fe_www_http" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-FE-WWW"
    port                 = 81
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 81
    health_check_path     = "/build.txt" # "/public/login"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}
# API
module "tg_fe_api_http" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-FE-API"
    port                 = 82
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 82
    health_check_path     = "/health/getstatus"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}
# WORDPRESS
module "tg_fe_cms_http" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-WORDPRESS"
    port                 = 80
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 80
    health_check_path     = "/"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}
# PING FEDERATE
module "tg_ping_federate" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-PING-FEDERATE"
    port                 = 9031
    protocol             = "HTTPS"
    deregistration_delay = "10"

    health_check_port     = 9031
    health_check_path     = "/pf/heartbeat.ping"
    health_check_protocol = "HTTPS"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = false
      cookie_duration = 86400
    }
  }
}

module "tg_ping_federate_app" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-PING-FEDERATE-APP"
    port                 = 9999
    protocol             = "HTTPS"
    deregistration_delay = "10"

    health_check_port     = 9999
    health_check_path     = "/pingfederate/app"
    health_check_protocol = "HTTPS"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = false
      cookie_duration = 86400
    }
  }
}
