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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class ResourceDashboard : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// VPC instance ID, such as `vpc-bq4bzxpj`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// Subnet instance ID, such as subnet-bthucmmy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// Classiclink.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Classiclink")]
        public ulong? Classiclink{ get; set; }

        /// <summary>
        /// Direct Connect gateway.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dcg")]
        public ulong? Dcg{ get; set; }

        /// <summary>
        /// Peering connection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pcx")]
        public ulong? Pcx{ get; set; }

        /// <summary>
        /// Total number of used IPs except for CVM IP, EIP and network probe IP. The three IP types will be independently counted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public ulong? Ip{ get; set; }

        /// <summary>
        /// NAT gateway.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nat")]
        public ulong? Nat{ get; set; }

        /// <summary>
        /// VPN gateway.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vpngw")]
        public ulong? Vpngw{ get; set; }

        /// <summary>
        /// Flow log.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowLog")]
        public ulong? FlowLog{ get; set; }

        /// <summary>
        /// Network probing.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkDetect")]
        public ulong? NetworkDetect{ get; set; }

        /// <summary>
        /// Network ACL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkACL")]
        public ulong? NetworkACL{ get; set; }

        /// <summary>
        /// Cloud Virtual Machine.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVM")]
        public ulong? CVM{ get; set; }

        /// <summary>
        /// Load balancer.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LB")]
        public ulong? LB{ get; set; }

        /// <summary>
        /// Relational database.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CDB")]
        public ulong? CDB{ get; set; }

        /// <summary>
        /// TencentDB for Memcached.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cmem")]
        public ulong? Cmem{ get; set; }

        /// <summary>
        /// Cloud time series database.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CTSDB")]
        public ulong? CTSDB{ get; set; }

        /// <summary>
        /// TencentDB for MariaDB (TDSQL).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MariaDB")]
        public ulong? MariaDB{ get; set; }

        /// <summary>
        /// TencentDB for SQL Server.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLServer")]
        public ulong? SQLServer{ get; set; }

        /// <summary>
        /// TencentDB for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Postgres")]
        public ulong? Postgres{ get; set; }

        /// <summary>
        /// Network attached storage.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NAS")]
        public ulong? NAS{ get; set; }

        /// <summary>
        /// Snova data warehouse.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Greenplumn")]
        public ulong? Greenplumn{ get; set; }

        /// <summary>
        /// Cloud Kafka (CKafka).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ckafka")]
        public ulong? Ckafka{ get; set; }

        /// <summary>
        /// Grocery.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Grocery")]
        public ulong? Grocery{ get; set; }

        /// <summary>
        /// Data encryption service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HSM")]
        public ulong? HSM{ get; set; }

        /// <summary>
        /// Game storage - Tcaplus.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tcaplus")]
        public ulong? Tcaplus{ get; set; }

        /// <summary>
        /// Cnas.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cnas")]
        public ulong? Cnas{ get; set; }

        /// <summary>
        /// HTAP database - TiDB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiDB")]
        public ulong? TiDB{ get; set; }

        /// <summary>
        /// EMR cluster.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Emr")]
        public ulong? Emr{ get; set; }

        /// <summary>
        /// SEAL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SEAL")]
        public ulong? SEAL{ get; set; }

        /// <summary>
        /// Cloud file storage - CFS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFS")]
        public ulong? CFS{ get; set; }

        /// <summary>
        /// Oracle.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Oracle")]
        public ulong? Oracle{ get; set; }

        /// <summary>
        /// ElasticSearch Service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticSearch")]
        public ulong? ElasticSearch{ get; set; }

        /// <summary>
        /// Blockchain service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TBaaS")]
        public ulong? TBaaS{ get; set; }

        /// <summary>
        /// Itop.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Itop")]
        public ulong? Itop{ get; set; }

        /// <summary>
        /// Cloud database audit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBAudit")]
        public ulong? DBAudit{ get; set; }

        /// <summary>
        /// Enterprise TencentDB - CynosDB for Postgres.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosDBPostgres")]
        public ulong? CynosDBPostgres{ get; set; }

        /// <summary>
        /// TencentDB for Redis.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redis")]
        public ulong? Redis{ get; set; }

        /// <summary>
        /// TencentDB for MongoDB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongoDB")]
        public ulong? MongoDB{ get; set; }

        /// <summary>
        /// A distributed cloud database - TencentDB for TDSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DCDB")]
        public ulong? DCDB{ get; set; }

        /// <summary>
        /// An enterprise-grade TencentDB - CynosDB for MySQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosDBMySQL")]
        public ulong? CynosDBMySQL{ get; set; }

        /// <summary>
        /// Subnets.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Subnet")]
        public ulong? Subnet{ get; set; }

        /// <summary>
        /// Route table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteTable")]
        public ulong? RouteTable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Classiclink", this.Classiclink);
            this.SetParamSimple(map, prefix + "Dcg", this.Dcg);
            this.SetParamSimple(map, prefix + "Pcx", this.Pcx);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Nat", this.Nat);
            this.SetParamSimple(map, prefix + "Vpngw", this.Vpngw);
            this.SetParamSimple(map, prefix + "FlowLog", this.FlowLog);
            this.SetParamSimple(map, prefix + "NetworkDetect", this.NetworkDetect);
            this.SetParamSimple(map, prefix + "NetworkACL", this.NetworkACL);
            this.SetParamSimple(map, prefix + "CVM", this.CVM);
            this.SetParamSimple(map, prefix + "LB", this.LB);
            this.SetParamSimple(map, prefix + "CDB", this.CDB);
            this.SetParamSimple(map, prefix + "Cmem", this.Cmem);
            this.SetParamSimple(map, prefix + "CTSDB", this.CTSDB);
            this.SetParamSimple(map, prefix + "MariaDB", this.MariaDB);
            this.SetParamSimple(map, prefix + "SQLServer", this.SQLServer);
            this.SetParamSimple(map, prefix + "Postgres", this.Postgres);
            this.SetParamSimple(map, prefix + "NAS", this.NAS);
            this.SetParamSimple(map, prefix + "Greenplumn", this.Greenplumn);
            this.SetParamSimple(map, prefix + "Ckafka", this.Ckafka);
            this.SetParamSimple(map, prefix + "Grocery", this.Grocery);
            this.SetParamSimple(map, prefix + "HSM", this.HSM);
            this.SetParamSimple(map, prefix + "Tcaplus", this.Tcaplus);
            this.SetParamSimple(map, prefix + "Cnas", this.Cnas);
            this.SetParamSimple(map, prefix + "TiDB", this.TiDB);
            this.SetParamSimple(map, prefix + "Emr", this.Emr);
            this.SetParamSimple(map, prefix + "SEAL", this.SEAL);
            this.SetParamSimple(map, prefix + "CFS", this.CFS);
            this.SetParamSimple(map, prefix + "Oracle", this.Oracle);
            this.SetParamSimple(map, prefix + "ElasticSearch", this.ElasticSearch);
            this.SetParamSimple(map, prefix + "TBaaS", this.TBaaS);
            this.SetParamSimple(map, prefix + "Itop", this.Itop);
            this.SetParamSimple(map, prefix + "DBAudit", this.DBAudit);
            this.SetParamSimple(map, prefix + "CynosDBPostgres", this.CynosDBPostgres);
            this.SetParamSimple(map, prefix + "Redis", this.Redis);
            this.SetParamSimple(map, prefix + "MongoDB", this.MongoDB);
            this.SetParamSimple(map, prefix + "DCDB", this.DCDB);
            this.SetParamSimple(map, prefix + "CynosDBMySQL", this.CynosDBMySQL);
            this.SetParamSimple(map, prefix + "Subnet", this.Subnet);
            this.SetParamSimple(map, prefix + "RouteTable", this.RouteTable);
        }
    }
}

