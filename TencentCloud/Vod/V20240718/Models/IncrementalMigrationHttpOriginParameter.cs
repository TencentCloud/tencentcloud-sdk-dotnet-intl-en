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

namespace TencentCloud.Vod.V20240718.Models
{
    using System.Collections.Generic;

    public class IncrementalMigrationHttpOriginParameter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// HTTP header transparent transmission info.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpHeaderInfo")]
        public IncrementalMigrationHttpHeaderInfo HttpHeaderInfo{ get; set; }

        /// <summary>
        /// Origin-pull protocol. Valid values:
        /// <li>HTTP: Force HTTP;</li>
        /// <li>HTTPS: Force HTTPS;</li>
        /// <li>FOLLOW: Follow request protocol.</li>If left blank, the default value is `FOLLOW`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Request parameter passthrough mode. Valid values:
        /// <li>FOLLOW: All passthrough;</li>
        /// <li>IGNORE: Ignore, no passthrough for all.</li> Default value `FOLLOW`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryStringFollowMode")]
        public string QueryStringFollowMode{ get; set; }

        /// <summary>
        /// HTTP Code for redirection, currently only support `301`, `302` and `307`. Default value is `302`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpRedirectCode")]
        public ulong? HttpRedirectCode{ get; set; }

        /// <summary>
        /// Origin server redirection follow mode. Valid values:
        /// <li>FOLLOW: Follow origin redirection;</li>
        /// <li>IGNORE: Ignore origin server redirection.</li> Default value `FOLLOW` follows origin server redirection, meaning when the origin server returns `3xx`, it will follow to the corresponding origin server to pull data by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginRedirectionFollowMode")]
        public string OriginRedirectionFollowMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "HttpHeaderInfo.", this.HttpHeaderInfo);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "QueryStringFollowMode", this.QueryStringFollowMode);
            this.SetParamSimple(map, prefix + "HttpRedirectCode", this.HttpRedirectCode);
            this.SetParamSimple(map, prefix + "OriginRedirectionFollowMode", this.OriginRedirectionFollowMode);
        }
    }
}

