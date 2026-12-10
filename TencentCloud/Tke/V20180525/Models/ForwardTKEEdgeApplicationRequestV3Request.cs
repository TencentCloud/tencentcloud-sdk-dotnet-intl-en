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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ForwardTKEEdgeApplicationRequestV3Request : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Access to request the cluster add-on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// Path to request the cluster add-on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// Data format allowed to receive the requested cluster add-on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Accept")]
        public string Accept{ get; set; }

        /// <summary>
        /// Data format for requesting the cluster add-on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// Data sent to request the cluster add-on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestBody")]
        public string RequestBody{ get; set; }

        /// <summary>
        /// Cluster name (for example, `cls-1234abcd`)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// Whether to encode the request content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodedBody")]
        public string EncodedBody{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Accept", this.Accept);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamSimple(map, prefix + "RequestBody", this.RequestBody);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "EncodedBody", this.EncodedBody);
        }
    }
}

