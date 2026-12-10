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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class MailConfiguration : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether to enable email sending. Valid values: `0` (no), `1` (yes).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendMail")]
        public long? SendMail{ get; set; }

        /// <summary>
        /// Region configuration, such as "ap-guangzhou" and "ap-shanghai". For the inspection email sending template, configure the region where you need to send the inspection email. For the subscription email sending template, configure the region where the current subscribed instance resides.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string[] Region{ get; set; }

        /// <summary>
        /// Sends a report with the specified health level, such as `HEALTH`, `SUB_HEALTH`, `RISK`, and `HIGH_RISK`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public string[] HealthStatus{ get; set; }

        /// <summary>
        /// Recipient ID. Either `ContactPerson` or `ContactGroup` should be passed in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactPerson")]
        public long?[] ContactPerson{ get; set; }

        /// <summary>
        /// Recipient group ID. Either `ContactPerson` or `ContactGroup` should be passed in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactGroup")]
        public long?[] ContactGroup{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SendMail", this.SendMail);
            this.SetParamArraySimple(map, prefix + "Region.", this.Region);
            this.SetParamArraySimple(map, prefix + "HealthStatus.", this.HealthStatus);
            this.SetParamArraySimple(map, prefix + "ContactPerson.", this.ContactPerson);
            this.SetParamArraySimple(map, prefix + "ContactGroup.", this.ContactGroup);
        }
    }
}

