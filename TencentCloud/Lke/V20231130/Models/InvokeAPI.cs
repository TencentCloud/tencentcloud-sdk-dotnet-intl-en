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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class InvokeAPI : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Request method, such as get/post.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// Request address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Header parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderValues")]
        public StrValue[] HeaderValues{ get; set; }

        /// <summary>
        /// Input parameter Query.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryValues")]
        public StrValue[] QueryValues{ get; set; }

        /// <summary>
        /// Original data of a Post request.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestPostBody")]
        public string RequestPostBody{ get; set; }

        /// <summary>
        /// Returned original data.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseBody")]
        public string ResponseBody{ get; set; }

        /// <summary>
        /// Output parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseValues")]
        public ValueInfo[] ResponseValues{ get; set; }

        /// <summary>
        /// Exception information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailMessage")]
        public string FailMessage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamArrayObj(map, prefix + "HeaderValues.", this.HeaderValues);
            this.SetParamArrayObj(map, prefix + "QueryValues.", this.QueryValues);
            this.SetParamSimple(map, prefix + "RequestPostBody", this.RequestPostBody);
            this.SetParamSimple(map, prefix + "ResponseBody", this.ResponseBody);
            this.SetParamArrayObj(map, prefix + "ResponseValues.", this.ResponseValues);
            this.SetParamSimple(map, prefix + "FailMessage", this.FailMessage);
        }
    }
}

