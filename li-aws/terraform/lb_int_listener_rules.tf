# /SOLR/*
resource "aws_lb_listener_rule" "alb_int_solr_http" {
  listener_arn = module.alb_int_listener_http.arn
  priority     = 2
  action {
    type             = "forward"
    target_group_arn = module.alb_be_solr.target_group_arn
  }
  condition {
    path_pattern {
      values = ["/solr/*"]
    }
  }

  condition {
    host_header {
      values = ["alb.${var.env.domains.private}"]
    }
  }

}

# CONTENT MANAGER
resource "aws_lb_listener_rule" "contentmanager_redirect" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 3

  action {
    type = "redirect"

    redirect {
      path        = "/content/manager/login"
      status_code = "HTTP_302"
    }

  }

  condition {
    host_header {
      values = ["contentmanager*.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/"]
    }
  }
}

# CONTENT VIEWER
resource "aws_lb_listener_rule" "contentviewer_redirect" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 5

  action {
    type = "redirect"

    redirect {
      path        = "/content/manager/login"
      status_code = "HTTP_302"
    }

  }

  condition {
    host_header {
      values = ["contentviewer*.${var.env.domains.public}"]
    }
  }

  condition {
    path_pattern {
      values = ["/"]
    }
  }
}

resource "aws_lb_listener_rule" "contenviewer_host_header" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 6

  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw.target_group_arn
  }

  condition {
    host_header {
      values = ["contentviewer.${var.env.domains.public}"]
    }
  }

}

resource "aws_lb_listener_rule" "solr_host_header" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 7

  action {
    type             = "forward"
    target_group_arn = module.alb_be_solr.target_group_arn
  }

  condition {
    host_header {
      values = ["solr.${var.env.domains.public}"]
    }
  }

}

resource "aws_lb_listener_rule" "alb_int_solr_https" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 100
  action {
    type             = "forward"
    target_group_arn = module.alb_be_solr.target_group_arn
  }
  condition {
    path_pattern {
      values = ["/solr/*"]
    }
  }
}

# FE PUBLISHER SSO TOKEN
resource "aws_lb_listener_rule" "alb_int_publisher_sso" {
  listener_arn = module.alb_int_listener_http.arn
  priority     = 20
  action {
    type             = "forward"
    target_group_arn = module.alb_be_cm_vw.target_group_arn
  }
  condition {
    path_pattern {
      values = ["/*/token*"]
    }
  }

}
