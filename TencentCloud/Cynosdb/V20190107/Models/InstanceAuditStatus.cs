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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class InstanceAuditStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Audit status. ON - Audit is enabled, OFF - Audit is disabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditStatus")]
        public string AuditStatus{ get; set; }

        /// <summary>
        /// Log retention period.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogExpireDay")]
        public ulong? LogExpireDay{ get; set; }

        /// <summary>
        /// High-frequency storage duration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLogExpireDay")]
        public ulong? HighLogExpireDay{ get; set; }

        /// <summary>
        /// Low-frequency storage duration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLogExpireDay")]
        public ulong? LowLogExpireDay{ get; set; }

        /// <summary>
        /// Log storage volume.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingAmount")]
        public float? BillingAmount{ get; set; }

        /// <summary>
        /// High-frequency storage volume.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRealStorage")]
        public float? HighRealStorage{ get; set; }

        /// <summary>
        /// Infrequent access storage size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowRealStorage")]
        public float? LowRealStorage{ get; set; }

        /// <summary>
        /// Whether full audit is enabled. true - Full audit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditAll")]
        public bool? AuditAll{ get; set; }

        /// <summary>
        /// Time when the audit service was activated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAt")]
        public string CreateAt{ get; set; }

        /// <summary>
        /// Instance-related information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceInfo")]
        public AuditInstanceInfo InstanceInfo{ get; set; }

        /// <summary>
        /// Total storage.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealStorage")]
        public float? RealStorage{ get; set; }

        /// <summary>
        /// Rule template applied to the instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleTemplateIds")]
        public string[] RuleTemplateIds{ get; set; }

        /// <summary>
        /// Whether to enable log delivery: ON, OFF
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deliver")]
        public string Deliver{ get; set; }

        /// <summary>
        /// Log shipping type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverSummary")]
        public DeliverSummary[] DeliverSummary{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "AuditStatus", this.AuditStatus);
            this.SetParamSimple(map, prefix + "LogExpireDay", this.LogExpireDay);
            this.SetParamSimple(map, prefix + "HighLogExpireDay", this.HighLogExpireDay);
            this.SetParamSimple(map, prefix + "LowLogExpireDay", this.LowLogExpireDay);
            this.SetParamSimple(map, prefix + "BillingAmount", this.BillingAmount);
            this.SetParamSimple(map, prefix + "HighRealStorage", this.HighRealStorage);
            this.SetParamSimple(map, prefix + "LowRealStorage", this.LowRealStorage);
            this.SetParamSimple(map, prefix + "AuditAll", this.AuditAll);
            this.SetParamSimple(map, prefix + "CreateAt", this.CreateAt);
            this.SetParamObj(map, prefix + "InstanceInfo.", this.InstanceInfo);
            this.SetParamSimple(map, prefix + "RealStorage", this.RealStorage);
            this.SetParamArraySimple(map, prefix + "RuleTemplateIds.", this.RuleTemplateIds);
            this.SetParamSimple(map, prefix + "Deliver", this.Deliver);
            this.SetParamArrayObj(map, prefix + "DeliverSummary.", this.DeliverSummary);
        }
    }
}

