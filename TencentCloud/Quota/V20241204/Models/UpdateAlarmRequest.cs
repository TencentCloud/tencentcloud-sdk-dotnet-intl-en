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

namespace TencentCloud.Quota.V20241204.Models
{
    using System.Collections.Generic;

    public class UpdateAlarmRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// Alarm rule name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Product ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public long? ProductId{ get; set; }

        /// <summary>
        /// Quota ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaId")]
        public long? QuotaId{ get; set; }

        /// <summary>
        /// 1: quota usage 2: quota usage rate 3: remaining quota 4: remaining quota rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metrics")]
        public long? Metrics{ get; set; }

        /// <summary>
        /// Specifies the Alarm threshold. valid values: 0-100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Threshold")]
        public long? Threshold{ get; set; }

        /// <summary>
        /// Alarm frequency.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Frequency")]
        public long? Frequency{ get; set; }

        /// <summary>
        /// Specifies the uin of the rule owner.
        /// Operates non-group account rules. this parameter can be omitted.
        /// Operates the organization account rule. specifies the uin of all users under the current rule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberUin")]
        public long? MemberUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "QuotaId", this.QuotaId);
            this.SetParamSimple(map, prefix + "Metrics", this.Metrics);
            this.SetParamSimple(map, prefix + "Threshold", this.Threshold);
            this.SetParamSimple(map, prefix + "Frequency", this.Frequency);
            this.SetParamSimple(map, prefix + "MemberUin", this.MemberUin);
        }
    }
}

