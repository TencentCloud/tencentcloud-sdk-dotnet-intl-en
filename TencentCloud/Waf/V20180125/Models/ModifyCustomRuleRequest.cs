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

    public class ModifyCustomRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Edited domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// Edited rule ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public ulong? RuleId{ get; set; }

        /// <summary>
        /// Edited rule name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// Executed actions: 0-allow, 1-block, 2-CAPTCHA, 3-observe, 4-redirect
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleAction")]
        public string RuleAction{ get; set; }

        /// <summary>
        /// Matching condition array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategies")]
        public Strategy[] Strategies{ get; set; }

        /// <summary>
        /// Version of WAF. clb-waf indicates CLB WAF; sparta-waf indicates SaaS WAF. sparta-waf by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edition")]
        public string Edition{ get; set; }

        /// <summary>
        /// Redirected URL when action is set to redirect, / by default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redirect")]
        public string Redirect{ get; set; }

        /// <summary>
        /// Whether to continue executing other check logic upon allowing. geoip: continue region blocking protection; cc: continue CC policy protection; owasp: continue web application protection; ai: continue AI engine protection; antileakage: continue information leakage prevention. If multiple values are entered, separate them with commas (,).
        /// The default value is "geoip,cc,owasp,ai,antileakage".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bypass")]
        public string Bypass{ get; set; }

        /// <summary>
        /// Priority, an integer from 1 to 100. The smaller the number, the higher the execution priority of this rule.
        /// 
        /// The default value is 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortId")]
        public ulong? SortId{ get; set; }

        /// <summary>
        /// Rule expiration deadline: 0 - permanently effective; other values correspond to the timestamp of the specified time.
        /// 
        /// The default value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public ulong? ExpireTime{ get; set; }

        /// <summary>
        /// Scheduled task type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobType")]
        public string JobType{ get; set; }

        /// <summary>
        /// Scheduled task configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobDateTime")]
        public JobDateTime JobDateTime{ get; set; }

        /// <summary>
        /// Rule source. This parameter checks whether the rule source is mini program.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Enabling status. Pass the value for rules of mini program risk control.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// ID of the blocked page
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageId")]
        public string PageId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "RuleAction", this.RuleAction);
            this.SetParamArrayObj(map, prefix + "Strategies.", this.Strategies);
            this.SetParamSimple(map, prefix + "Edition", this.Edition);
            this.SetParamSimple(map, prefix + "Redirect", this.Redirect);
            this.SetParamSimple(map, prefix + "Bypass", this.Bypass);
            this.SetParamSimple(map, prefix + "SortId", this.SortId);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "JobType", this.JobType);
            this.SetParamObj(map, prefix + "JobDateTime.", this.JobDateTime);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "PageId", this.PageId);
        }
    }
}

