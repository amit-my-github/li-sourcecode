resource "aws_acm_certificate" "certificate" {
  domain_name       = var.certificate.domain_name
  validation_method = var.certificate.validation_method

  tags = {
    Name        = var.certificate.domain_name
    Environment = var.certificate.environment
  }

  # lifecycle {
  #   create_before_destroy = true
  # }
}

resource "aws_route53_record" "validation" {
  for_each = {
    for dvo in aws_acm_certificate.certificate.domain_validation_options : dvo.domain_name => {
      name   = dvo.resource_record_name
      record = dvo.resource_record_value
      type   = dvo.resource_record_type
    }
  }

  allow_overwrite = true
  name            = each.value.name
  records         = [each.value.record]
  ttl             = 60
  type            = each.value.type
  zone_id         = var.certificate.zone_id
}

resource "aws_acm_certificate_validation" "validated" {
  certificate_arn         = aws_acm_certificate.certificate.arn
  validation_record_fqdns = [for record in aws_route53_record.validation : record.fqdn]
}
