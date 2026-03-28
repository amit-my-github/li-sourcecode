# SOLR NINTEC
module "alb_be_solr_nintec" {
  source = "../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-SOLR-NINTEC"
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

resource "aws_lb_target_group_attachment" "lb_tg_attachment_server_group_nintec" {
  count = var.env.be_solr.number_of_instances

  target_group_arn = module.alb_be_solr_nintec.target_group_arn
  target_id        = element(split(",", join(",", module.be_solr.*.id)), count.index)
  port             = 8983
}

resource "aws_lb_listener_rule" "solr_host_header_nintec" {
  listener_arn = module.alb_listener_https.arn
  priority     = 5

  action {
    type             = "forward"
    target_group_arn = module.alb_be_solr_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/solr/*"]
    }
  }

  condition {
    source_ip {
      values = ["180.211.102.210/32", "202.131.103.131/32", "113.212.84.156/32"]
    }
  }

}

resource "aws_lb_listener_rule" "solr_host_header_nintec_1" {
  listener_arn = module.alb_listener_https.arn
  priority     = 6

  action {
    type             = "forward"
    target_group_arn = module.alb_be_solr_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/solr/*"]
    }
  }

  condition {
    source_ip {
      values = ["103.59.56.122/32", "27.109.24.242/32"]
    }
  }

}


# VIEWER NINTEC
module "alb_be_cm_vw_nintec" {
  source = "../modules/lb/application/target_group"

  target_group = {
    vpc_id               = var.env.vpc_id
    name                 = "TG-BE-VW-NINTEC"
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

resource "aws_lb_target_group_attachment" "lb_tg_attachment_server_group_nintec_viewer" {
  count = var.env.be_cm_vw.number_of_instances

  target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  target_id        = element(split(",", join(",", module.be_cm_vw.*.id)), count.index)
  port             = 8181
}


resource "aws_lb_listener_rule" "contenviewer_host_header_nintec" {
  listener_arn = module.alb_listener_https.arn
  priority     = 7

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/content/*"]
    }
  }

  condition {
    source_ip {
      values = ["180.211.102.210/32", "202.131.103.131/32", "113.212.84.156/32"]
    }
  }

}

resource "aws_lb_listener_rule" "contenviewer_host_header_nintec_1" {
  listener_arn = module.alb_listener_https.arn
  priority     = 8

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/content/*"]
    }
  }

  condition {
    source_ip {
      values = ["103.59.56.122/32", "27.109.24.242/32"]
    }
  }

}


resource "aws_lb_listener_rule" "contenviewer_resources_nintec" {
  listener_arn = module.alb_listener_https.arn
  priority     = 9

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/resources/*"]
    }
  }

  condition {
    source_ip {
      values = ["180.211.102.210/32", "202.131.103.131/32", "113.212.84.156/32"]
    }
  }

}

resource "aws_lb_listener_rule" "contenviewer_resources_nintec_1" {
  listener_arn = module.alb_listener_https.arn
  priority     = 10

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/resources/*"]
    }
  }

  condition {
    source_ip {
      values = ["103.59.56.122/32", "27.109.24.242/32"]
    }
  }

}

resource "aws_lb_listener_rule" "backoffice_nintec" {
  listener_arn = module.alb_listener_https.arn
  priority     = 11

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/backoffice*", "/etiketta/*"]
    }
  }

  condition {
    source_ip {
      values = ["180.211.102.210/32", "202.131.103.131/32"]
    }
  }

}

resource "aws_lb_listener_rule" "backoffice_nintec_1" {
  listener_arn = module.alb_listener_https.arn
  priority     = 12

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/backoffice*", "/etiketta/*"]
    }
  }

  condition {
    source_ip {
      values = ["103.59.56.122/32", "27.109.24.242/32"]
    }
  }

}

resource "aws_lb_listener_rule" "backoffice_nintec_2" {
  listener_arn = module.alb_listener_https.arn
  priority     = 13

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/backoffice*", "/etiketta/*"]
    }
  }

  condition {
    source_ip {
      values = ["113.212.84.156/32"]
    }
  }

}

resource "aws_lb_listener_rule" "autocomplete_nintec" {
  listener_arn = module.alb_listener_https.arn
  priority     = 14

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/autocomplete/*"]
    }
  }

  condition {
    source_ip {
      values = ["180.211.102.210/32", "202.131.103.131/32", "113.212.84.156/32"]
    }
  }

}

resource "aws_lb_listener_rule" "autocomplete_nintec_1" {
  listener_arn = module.alb_listener_https.arn

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["web.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/autocomplete/*"]
    }
  }

  condition {
    source_ip {
      values = ["103.59.56.122/32", "27.109.24.242/32"]
    }
  }

}
