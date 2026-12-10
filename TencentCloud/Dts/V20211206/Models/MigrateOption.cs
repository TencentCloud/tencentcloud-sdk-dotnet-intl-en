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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class MigrateOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Migration object option, which specifies the database and table objects to be migrated by the migration service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseTable")]
        public DatabaseTableObject DatabaseTable{ get; set; }

        /// <summary>
        /// <p>Migration type. Valid values: full (full migration), structure (structure migration), and fullAndIncrement (full and incremental migration). Default value: fullAndIncrement. Note that redis and keewidb only support the fullAndIncrement type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrateType")]
        public string MigrateType{ get; set; }

        /// <summary>
        /// <p>Data consistency check option. By default, consistency check is disabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Consistency")]
        public ConsistencyOption Consistency{ get; set; }

        /// <summary>
        /// <p>Specifies whether to migrate accounts. Valid values: true (migrate accounts) and false (do not migrate accounts).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMigrateAccount")]
        public bool? IsMigrateAccount{ get; set; }

        /// <summary>
        /// <p>Specifies whether to use the Root account of the source database to overwrite the target database. Valid values: false (do not overwrite) and true (overwrite). This parameter should be set to false when migrating selected databases or tables or performing structure migration. Note that this parameter is only valid for legacy migration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOverrideRoot")]
        public bool? IsOverrideRoot{ get; set; }

        /// <summary>
        /// <p>Specifies whether to set the target database to read-only during migration (only valid for mysql). Valid values: true (set to read-only) and false (do not set to read-only, default).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDstReadOnly")]
        public bool? IsDstReadOnly{ get; set; }

        /// <summary>
        /// <p>Other additional information. Extra parameters can be set for specific databases.<br>For Redis, the following parameters can be defined:<br>[&quot;DstWriteMode&quot;:normal,     Target database write mode. Valid values: clearData (clear the data of the target instance), overwrite (execute the task in overwrite mode), and normal (require the target database to be empty; otherwise, the check fails). If not specified, the task is executed in overwrite mode by default.    &quot;IsDstReadOnly&quot;:true,     Specifies whether to set the target database to read-only during migration. Valid values: true (set to read-only) and false (do not set to read-only).     &quot;ClientOutputBufferHardLimit&quot;:512,     Hard capacity limit of the replica buffer (MB).     &quot;ClientOutputBufferSoftLimit&quot;:512,     Soft capacity limit of the replica buffer (MB).     &quot;ClientOutputBufferPersistTime&quot;:60, Duration of the soft limit of the replica buffer (seconds).     &quot;ReplBacklogSize&quot;:512,     Capacity limit of the ring buffer (MB).     &quot;ReplTimeout&quot;:120,        Replication timeout (seconds).     &quot;IsExpireKey&quot;:&quot;true&quot;, Automatically evicts expired keys.]</p><p>For Tidb, the following parameters can be defined:<br>[&quot;tidb_increment_enable&quot;:true,     Incremental migration switch. Valid values: true (enable incremental migration, and the platform extracts the user-created Kafka configuration from the following ticdc_kafka_* fields) and false or not passed (only perform structure and full migration, and ignore all ticdc_kafka_* fields). The value must strictly match the string true (case-insensitive) to enable incremental migration.    &quot;ticdc_kafka_broker&quot;:&quot;1.1.1.1:9092&quot;,     Kafka broker address for TiCDC output (user-created Kafka; the platform is not responsible for creating or reclaiming topics). Required when incremental migration is enabled.    &quot;ticdc_kafka_topic&quot;:&quot;tidb_topic&quot;,     Kafka topic for TiCDC output. Required when incremental migration is enabled (optional for connectivity test scenarios).    &quot;ticdc_kafka_data_format&quot;:&quot;open-protocol&quot;,     Data format. Valid values: open-protocol (default if not passed) and canal-json. Other values fail the check.    &quot;ticdc_kafka_security_protocol&quot;:&quot;PLAINTEXT&quot;,     Transport layer security protocol. Valid values: PLAINTEXT (default, no authentication, and the following authentication fields are ignored), SASL_PLAINTEXT, and SASL_SSL. Other values fail the check.    &quot;ticdc_kafka_sasl_mechanism&quot;:&quot;SCRAM-SHA-256&quot;,     SASL authentication mechanism. Valid values: SCRAM-SHA-256 and SCRAM-SHA-512. Required when security_protocol is SASL_PLAINTEXT or SASL_SSL.    &quot;ticdc_kafka_username&quot;:&quot;user&quot;,     Kafka SASL username. Required when security_protocol is SASL_PLAINTEXT or SASL_SSL.    &quot;ticdc_kafka_password&quot;:&quot;password&quot;,     Kafka SASL password. Required when security_protocol is SASL_PLAINTEXT or SASL_SSL (not trimmed, leading and trailing spaces are allowed).    &quot;ticdc_kafka_ssl_ca_base64_content&quot;:&quot;base64 string&quot;,     Base64-encoded CA certificate content. Only used when security_protocol=SASL_SSL. Optional (empty means trusting the system root certificates).]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraAttr")]
        public KeyValuePairOption[] ExtraAttr{ get; set; }

        /// <summary>
        /// <p>pgsql migration category. Valid values: logical (logical migration) and physical (physical migration).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrateWay")]
        public string MigrateWay{ get; set; }

        /// <summary>
        /// <p>Rate limiting parameters in the migration configuration phase.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimit")]
        public RateLimit RateLimit{ get; set; }

        /// <summary>
        /// <p>DDL policy for skipping errors.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipDdlOnError")]
        public SkipDdlOnError SkipDdlOnError{ get; set; }

        /// <summary>
        /// <p>Account list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountList")]
        public AccountOption[] AccountList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "DatabaseTable.", this.DatabaseTable);
            this.SetParamSimple(map, prefix + "MigrateType", this.MigrateType);
            this.SetParamObj(map, prefix + "Consistency.", this.Consistency);
            this.SetParamSimple(map, prefix + "IsMigrateAccount", this.IsMigrateAccount);
            this.SetParamSimple(map, prefix + "IsOverrideRoot", this.IsOverrideRoot);
            this.SetParamSimple(map, prefix + "IsDstReadOnly", this.IsDstReadOnly);
            this.SetParamArrayObj(map, prefix + "ExtraAttr.", this.ExtraAttr);
            this.SetParamSimple(map, prefix + "MigrateWay", this.MigrateWay);
            this.SetParamObj(map, prefix + "RateLimit.", this.RateLimit);
            this.SetParamObj(map, prefix + "SkipDdlOnError.", this.SkipDdlOnError);
            this.SetParamArrayObj(map, prefix + "AccountList.", this.AccountList);
        }
    }
}

