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

    public class ForceRedirect : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Access the forced redirect configuration switch. Value:
        /// <li>`on`: Enable;</li>
        /// <li>`off`: Cache.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Access forced redirect type:
        /// <li>http: Force HTTP redirection</li>
        /// <li>`https`: Force HTTPS redirect</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectType")]
        public string RedirectType{ get; set; }

        /// <summary>
        /// Status code returned for forced redirection. Supports 301 and 302.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectStatusCode")]
        public ulong? RedirectStatusCode{ get; set; }

        /// <summary>
        /// Whether to return the added header during forced redirection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CarryHeaders")]
        public string CarryHeaders{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "RedirectType", this.RedirectType);
            this.SetParamSimple(map, prefix + "RedirectStatusCode", this.RedirectStatusCode);
            this.SetParamSimple(map, prefix + "CarryHeaders", this.CarryHeaders);
        }
    }
}

