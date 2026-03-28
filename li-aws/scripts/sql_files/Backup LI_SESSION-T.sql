exec msdb.dbo.rds_backup_database
        @source_db_name='LI_SESSION',
        @s3_arn_to_backup_to='arn:aws:s3:::li-aws-t/backups/mssql/fe/LI_SESSION.bak',
        @overwrite_S3_backup_file=1,
        @type='FULL';