# FE APPLICATION SERVER
resource "aws_instance" "fe_batch" {

  count                  = var.instance.count
  ami                    = var.instance.fe_batch.ami
  iam_instance_profile   = "LI-FE-BATCH-${upper(var.instance.env.names.short)}"
  instance_type          = var.instance.fe_batch.instance_type
  key_name               = "bastion-${var.instance.env.names.single}"
  subnet_id              = var.instance.env.subnets.bke[count.index]
  vpc_security_group_ids = var.instance.vpc_security_group_ids

  root_block_device {
    delete_on_termination = var.instance.fe_batch.delete_on_termination
    encrypted             = true
    tags                  = var.instance.env.tmp_tag_fix
    volume_size           = 50
  }

  tags = {
    aws_env                = var.instance.env.names.short
    build_env              = var.instance.env.names.single
    ec2_service_monitoring = "AHS_MQLS_WHS"
    Environment            = var.instance.env.names.full
    fe                     = "app"
    fe_batch               = var.instance.env.names.single
    fe_batch_deploy_zone   = replace(var.instance.env.availability_zones[count.index], "-", "_")
    li                     = "fe"
    li_fe                  = var.instance.env.names.single
    li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
    map-migrated           = var.instance.fe_batch.map_migrated[count.index]
    Name                   = "${var.instance.fe_batch.hostname}${count.index + 1}"
    OS                     = "windows"
  }
}

resource "null_resource" "fe_batch" {
  count = var.instance.count

  depends_on = [
    aws_ebs_volume.windows_data
  ]

  triggers = {
    cluster_instance_ids = join(",", aws_instance.fe_batch.*.id)
  }

  provisioner "local-exec" {
    command    = "ansible-playbook ../../ansible/configure_fe.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    on_failure = continue
  }

}
# INTERNAL DOMAIN (LB)
resource "aws_route53_record" "fe_batch" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.fe_batch[count.index].private_ip]

}
