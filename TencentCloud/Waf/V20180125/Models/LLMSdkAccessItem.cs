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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class LLMSdkAccessItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Service id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>Service name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Remarks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>SDK access source. This parameter is optional.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkSource")]
        public string SdkSource{ get; set; }

        /// <summary>
        /// <p>Master switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainStatus")]
        public bool? MainStatus{ get; set; }

        /// <summary>
        /// <p>Rate limiting switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitRuleStatus")]
        public bool? LimitRuleStatus{ get; set; }

        /// <summary>
        /// <p>Content security switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentRuleStatus")]
        public bool? ContentRuleStatus{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>Modification time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public ulong? UpdateTime{ get; set; }

        /// <summary>
        /// <p>Number of rate limiting rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitRuleCount")]
        public ulong? LimitRuleCount{ get; set; }

        /// <summary>
        /// <p>Number of content security rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentRuleCount")]
        public ulong? ContentRuleCount{ get; set; }

        /// <summary>
        /// <p>Tool call protection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolCallStatus")]
        public bool? ToolCallStatus{ get; set; }

        /// <summary>
        /// <p>llm inference protection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LLMProtectStatus")]
        public bool? LLMProtectStatus{ get; set; }

        /// <summary>
        /// <p>Content compliance detection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentComplianceStatus")]
        public bool? ContentComplianceStatus{ get; set; }

        /// <summary>
        /// <p>dlp protection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DLPStatus")]
        public bool? DLPStatus{ get; set; }

        /// <summary>
        /// <p>skills protection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillsStatus")]
        public bool? SkillsStatus{ get; set; }

        /// <summary>
        /// <p>Intent recognition detection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentStatus")]
        public bool? IntentStatus{ get; set; }

        /// <summary>
        /// <p>Malicious URL detection switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlDetectStatus")]
        public bool? UrlDetectStatus{ get; set; }

        /// <summary>
        /// <p>Number of effective rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveRules")]
        public long? EffectiveRules{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "SdkSource", this.SdkSource);
            this.SetParamSimple(map, prefix + "MainStatus", this.MainStatus);
            this.SetParamSimple(map, prefix + "LimitRuleStatus", this.LimitRuleStatus);
            this.SetParamSimple(map, prefix + "ContentRuleStatus", this.ContentRuleStatus);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "LimitRuleCount", this.LimitRuleCount);
            this.SetParamSimple(map, prefix + "ContentRuleCount", this.ContentRuleCount);
            this.SetParamSimple(map, prefix + "ToolCallStatus", this.ToolCallStatus);
            this.SetParamSimple(map, prefix + "LLMProtectStatus", this.LLMProtectStatus);
            this.SetParamSimple(map, prefix + "ContentComplianceStatus", this.ContentComplianceStatus);
            this.SetParamSimple(map, prefix + "DLPStatus", this.DLPStatus);
            this.SetParamSimple(map, prefix + "SkillsStatus", this.SkillsStatus);
            this.SetParamSimple(map, prefix + "IntentStatus", this.IntentStatus);
            this.SetParamSimple(map, prefix + "UrlDetectStatus", this.UrlDetectStatus);
            this.SetParamSimple(map, prefix + "EffectiveRules", this.EffectiveRules);
        }
    }
}

