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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class AutoRewriteRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// CLB instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerId")]
        public string LoadBalancerId{ get; set; }

        /// <summary>
        /// `HTTPS:443` listener ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// The domain name to be redirected under the listener `HTTPS:443`. If it is left empty, all domain names under the listener `HTTPS:443` will be configured with redirects.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domains")]
        public string[] Domains{ get; set; }

        /// <summary>
        /// Redirection status code. Valid values: 301, 302, and 307.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RewriteCodes")]
        public long?[] RewriteCodes{ get; set; }

        /// <summary>
        /// Whether the matched URL is carried in redirection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TakeUrls")]
        public bool?[] TakeUrls{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LoadBalancerId", this.LoadBalancerId);
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamArraySimple(map, prefix + "Domains.", this.Domains);
            this.SetParamArraySimple(map, prefix + "RewriteCodes.", this.RewriteCodes);
            this.SetParamArraySimple(map, prefix + "TakeUrls.", this.TakeUrls);
        }
    }
}

