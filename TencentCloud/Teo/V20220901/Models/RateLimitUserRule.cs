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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class RateLimitUserRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rate limit statistical threshold, in times. Value range: 0-4294967294.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Threshold")]
        public long? Threshold{ get; set; }

        /// <summary>
        /// Rate limit statistical time. Value range: 10/20/30/40/50/60. Unit: seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public long? Period{ get; set; }

        /// <summary>
        /// Rule name can only contain English characters, digits, and underscores, and cannot begin with an underscore.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// Handling action. Valid values: <li>monitor: observe;</li> <li>drop: block;</li><li> redirect: redirect;</li><li> page: specified page;</li><li>alg: JavaScript challenge.</li>	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Penalty duration. Value range: 0-2 days.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PunishTime")]
        public long? PunishTime{ get; set; }

        /// <summary>
        /// Penalty duration unit. Valid values:
        /// <li>second: second;</li>
        /// <li>minutes: minute;</li>
        /// <li>hour: hour.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PunishTimeUnit")]
        public string PunishTimeUnit{ get; set; }

        /// <summary>
        /// Rule status. Valid values:
        /// <li>on: enabled</li>
        /// <li>off: Disable.</li>Default on takes effect.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleStatus")]
        public string RuleStatus{ get; set; }

        /// <summary>
        /// Rule details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclConditions")]
        public AclCondition[] AclConditions{ get; set; }

        /// <summary>
        /// Rule weight. Value range: 0-100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RulePriority")]
        public long? RulePriority{ get; set; }

        /// <summary>
        /// Rule Id. Output only.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public long? RuleID{ get; set; }

        /// <summary>
        /// Filter word. Valid values:
        /// <li>sip: Client IP.</li>
        /// Defaults to an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreqFields")]
        public string[] FreqFields{ get; set; }

        /// <summary>
        /// Update time. Output usage only. Defaults to the current time when modified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Statistical scope. Valid values:
        /// <li>source_to_eo: (Response) Origin server to EdgeOne;</li>
        /// <li>client_to_eo: (request) Client to EdgeOne.</li>
        /// Default value: source_to_eo.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreqScope")]
        public string[] FreqScope{ get; set; }

        /// <summary>
        /// Name of the custom return page. Required when Action is page, and cannot be empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Custom response Id, which can be obtained through the API for querying the custom error page list. The default value is default, which uses the system default page. Required and cannot be empty when Action is page.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomResponseId")]
        public string CustomResponseId{ get; set; }

        /// <summary>
        /// code of the custom return page. Required when Action is page. The value cannot be empty. Value range: 100-600. 3xx response codes are unsupported. Default value: 567.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseCode")]
        public long? ResponseCode{ get; set; }

        /// <summary>
        /// Address for redirection. Required when Action is `redirect` and cannot be empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectUrl")]
        public string RedirectUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Threshold", this.Threshold);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "PunishTime", this.PunishTime);
            this.SetParamSimple(map, prefix + "PunishTimeUnit", this.PunishTimeUnit);
            this.SetParamSimple(map, prefix + "RuleStatus", this.RuleStatus);
            this.SetParamArrayObj(map, prefix + "AclConditions.", this.AclConditions);
            this.SetParamSimple(map, prefix + "RulePriority", this.RulePriority);
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamArraySimple(map, prefix + "FreqFields.", this.FreqFields);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArraySimple(map, prefix + "FreqScope.", this.FreqScope);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "CustomResponseId", this.CustomResponseId);
            this.SetParamSimple(map, prefix + "ResponseCode", this.ResponseCode);
            this.SetParamSimple(map, prefix + "RedirectUrl", this.RedirectUrl);
        }
    }
}

