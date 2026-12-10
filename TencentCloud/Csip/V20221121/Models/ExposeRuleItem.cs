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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ExposeRuleItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Rule type.</p><p>Valid values:</p><ul><li>backendhost_high_baseline_risk: The backend host has weak passwords or unauthorized access.</li><li>all_port_open: All ports are open to the public.</li><li>use_high_risk_port: High-risk port numbers are used.</li><li>port_range_open: A range of ports is open to the public.</li><li>waf_access_no_acl: Waf is connected but no origin-pull ACL is configured.</li><li>use_unstandard_port: Non-standard port numbers are used.</li><li>unknown_asset: Shadow assets are detected.</li><li>unaccess_asset: The asset is currently inaccessible.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// <p>Risk level.</p><p>Valid values:</p><ul><li>emergency: Emergency</li><li>high: High</li><li>medium: Medium</li><li>low: Low</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Severity")]
        public string Severity{ get; set; }

        /// <summary>
        /// <p>rule name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// <p>Fix suggestion.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixAdvice")]
        public string FixAdvice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "Severity", this.Severity);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "FixAdvice", this.FixAdvice);
        }
    }
}

