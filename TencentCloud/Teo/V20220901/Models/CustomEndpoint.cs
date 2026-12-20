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

    public class CustomEndpoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Address of the custom HTTP API for real-time log shipping. Currently, only HTTP and HTTPS protocols are supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Custom SecretId used for generating an encrypted signature. This parameter is required if the origin server needs authentication.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessId")]
        public string AccessId{ get; set; }

        /// <summary>
        /// Custom SecretKey used for generating an encrypted signature. This parameter is required if the origin server needs authentication.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKey")]
        public string AccessKey{ get; set; }

        /// <summary>
        /// Type of data compression. Valid values:<li>gzip: gzip compression.</li>If this parameter is not input, compression is disabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressType")]
        public string CompressType{ get; set; }

        /// <summary>
        /// Application-layer protocol type used when shipping logs via POST requests. Valid values: 
        /// <li>http: HTTP protocol</li>
        /// <li>https: HTTPS protocol</li>If this parameter is not input, the protocol type is parsed from the URL address you input by default.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Custom request header carried in log shipping. For a header carried by default in EdgeOne log pushing, such as Content-Type, the header value you input will overwrite the default value. The header value references a single variable ${batchSize} to obtain the number of log entries included in each POST request.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public Header[] Headers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "AccessId", this.AccessId);
            this.SetParamSimple(map, prefix + "AccessKey", this.AccessKey);
            this.SetParamSimple(map, prefix + "CompressType", this.CompressType);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
        }
    }
}

