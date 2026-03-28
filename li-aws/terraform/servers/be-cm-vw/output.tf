output "id" {
  value = join(",", aws_instance.be_cm_vw.*.id)
}
