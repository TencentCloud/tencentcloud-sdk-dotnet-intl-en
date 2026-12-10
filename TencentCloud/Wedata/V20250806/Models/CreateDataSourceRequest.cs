/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class CreateDataSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data source item ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Data source name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Data source type: enumeration value.
        /// 
        /// - MYSQL
        /// - TENCENT_MYSQL
        /// - POSTGRE
        /// - ORACLE
        /// - SQLSERVER
        /// - FTP
        /// - HIVE
        /// - HUDI
        /// - HDFS
        /// - ICEBERG
        /// - KAFKA
        /// - DTS_KAFKA
        /// - HBASE
        /// - SPARK
        /// - TBASE
        /// - DB2
        /// - DM
        /// - GAUSSDB
        /// - GBASE
        /// - IMPALA
        /// - ES
        /// - TENCENT_ES
        /// - GREENPLUM
        /// - SAP_HANA
        /// - SFTP
        /// - OCEANBASE
        /// - CLICKHOUSE
        /// - KUDU
        /// - VERTICA
        /// - REDIS
        /// - COS
        /// - DLC
        /// - DORIS
        /// - CKAFKA
        /// - S3_DATAINSIGHT
        /// - TDSQL
        /// - TDSQL_MYSQL
        /// - MONGODB
        /// - TENCENT_MONGODB
        /// - REST_API
        /// - TiDB
        /// - StarRocks
        /// - Trino
        /// - Kyuubi
        /// - TCHOUSE_X
        /// - TCHOUSE_P
        /// - TCHOUSE_C
        /// - TCHOUSE_D
        /// - INFLUXDB
        /// - BIG_QUERY
        /// - SSH
        /// - BLOB
        /// - TDSQL_POSTGRE
        /// - GDB
        /// - TDENGINE
        /// - TDSQLC
        /// - FileSystem
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Configuration message of data sources is stored in JSON KV, based on data source type, KV storage information varies.
        /// 
        /// > deployType: 
        /// CONNSTR_PUBLICDB (public network instance). 
        /// CONNSTR_CVMDB (self-built instance).
        /// Cloud INSTANCE.
        /// 
        /// ```
        /// mysql: self-built instance.
        /// {
        ///     "deployType": "CONNSTR_CVMDB",
        ///     "url": "jdbc:mysql://1.1.1.1:1111/example#test#123456",
        ///     "username": "root",
        ///     "password": "example#test#123456",
        ///     "region": "ap-shanghai",
        ///     "vpcId": "vpc-kprq42yo",
        ///     "type": "MYSQL"
        /// }
        /// mysql: cloud instance.
        /// {
        ///     "instanceid": "cdb-12uxdo5e",
        ///     "db": "db",
        ///     "region": "ap-shanghai",
        ///     "username": "msyql",
        ///     "password": "example#test#123456",
        ///     "deployType": "INSTANCE",
        ///     "type": "TENCENT_MYSQL"
        /// }
        /// sql_server: 
        /// {
        ///     "deployType": "CONNSTR_PUBLICDB",
        ///     "url": "jdbc:sqlserver://1.1.1.1:223;example#test#123456",
        ///     "username": "user_1",
        ///     "password": "example#test#123456",
        ///     "type": "SQLSERVER"
        /// }
        /// redis:
        ///     redisType:
        /// -Account-Free.
        /// -SELF_ACCOUNT (custom account).
        /// {
        ///     "deployType": "CONNSTR_PUBLICDB",
        ///     "username":""
        ///     "password": "example#test#123456",
        ///     "ip": "1.1.1.1",
        ///     "port": "6379",
        ///     "redisType": "NO_ACCOUT",
        ///     "type": "REDIS"
        /// }
        /// oracle: 
        /// {
        ///     "deployType": "CONNSTR_CVMDB",
        ///     "url": "jdbc:oracle:thin:@1.1.1.1:1521:example#test#123456",
        ///     "username": "oracle",
        ///     "password": "example#test#123456",
        ///     "region": "ap-shanghai",
        ///     "vpcId": "vpc-kprq42yo",
        ///     "type": "ORACLE"
        /// }
        /// mongodb:
        /// advanceParams (custom parameters, which will be appended to the url).
        /// {
        ///     "advanceParams": [
        ///         {
        ///             "key": "authSource",
        ///             "value": "auth"
        ///         }
        ///     ],
        ///     "db": "admin",
        ///     "deployType": "CONNSTR_PUBLICDB",
        ///     "username": "user",
        ///     "password": "example#test#123456",
        ///     "type": "MONGODB",
        ///     "host": "1.1.1.1:9200"
        /// }
        /// postgresql:
        /// {
        ///     "deployType": "CONNSTR_PUBLICDB",
        ///     "url": "jdbc:postgresql://1.1.1.1:1921/example#test#123456",
        ///     "username": "user",
        ///     "password": "example#test#123456",
        ///     "type": "POSTGRE"
        /// }
        /// kafka:
        ///     authType:
        ///         - sasl
        ///         - jaas
        ///         - sasl_plaintext
        ///         - sasl_ssl
        ///         - GSSAPI
        ///     ssl:
        ///         -PLAIN
        ///         -GSSAPI
        /// {
        ///     "deployType": "CONNSTR_PUBLICDB",
        ///     "host": "1.1.1.1:9092",
        ///     "ssl": "GSSAPI",
        ///     "authType": "sasl",
        ///     "type": "KAFKA",
        ///     "principal": "aaaa",
        ///     "serviceName": "kafka"
        /// }
        /// 
        /// cos:
        /// {
        ///     "region": "ap-shanghai",
        ///     "deployType": "INSTANCE",
        ///     "secretId": "aaaaa",
        ///     "secretKey": "example#test#123456",
        ///     "bucket": "aaa",
        ///     "type": "COS"
        /// }
        /// 
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProdConProperties")]
        public string ProdConProperties{ get; set; }

        /// <summary>
        /// Development environment data source configuration info. if the project is in standard mode, this field is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevConProperties")]
        public string DevConProperties{ get; set; }

        /// <summary>
        /// Upload data source file in production environment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProdFileUpload")]
        public DataSourceFileUpload ProdFileUpload{ get; set; }

        /// <summary>
        /// Upload the data source file in the development environment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevFileUpload")]
        public DataSourceFileUpload DevFileUpload{ get; set; }

        /// <summary>
        /// Data source display name for visual inspection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// Data source description information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "ProdConProperties", this.ProdConProperties);
            this.SetParamSimple(map, prefix + "DevConProperties", this.DevConProperties);
            this.SetParamObj(map, prefix + "ProdFileUpload.", this.ProdFileUpload);
            this.SetParamObj(map, prefix + "DevFileUpload.", this.DevFileUpload);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

