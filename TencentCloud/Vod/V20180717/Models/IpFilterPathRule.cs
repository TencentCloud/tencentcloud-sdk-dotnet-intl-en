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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class IpFilterPathRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP allowlist/blocklist type:
        /// <li>whitelist: allowlist;</li>
        /// <li>blocklist: Blocklist.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterType")]
        public string FilterType{ get; set; }

        /// <summary>
        /// IP blocklist/allowlist list, supporting IPs in X.X.X.X format or network segments in /8, /16, or /24 format.
        /// You can fill up to 50 allowlist entries or 50 blocklist entries.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public string[] Filters{ get; set; }

        /// <summary>
        /// Rule type:
        /// <li>all: All files take effect;</li>
        /// <li>file: The specified file suffix takes effect;</li>
        /// <li>directory: The specified path takes effect;</li>
        /// <li>path: The absolute path takes effect.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// Matching content under the corresponding type of RuleType:
        /// <li>Fill with * when set to all;</li>
        /// <li>For file, fill in the extension, such as jpg or txt;</li>
        /// <li>For directory, fill in the path, such as /xxx/test/;</li>
        /// <li>For path, fill in the absolute path, such as /xxx/test.html.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RulePaths")]
        public string[] RulePaths{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FilterType", this.FilterType);
            this.SetParamArraySimple(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamArraySimple(map, prefix + "RulePaths.", this.RulePaths);
        }
    }
}

