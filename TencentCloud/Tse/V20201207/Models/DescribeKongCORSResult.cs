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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class DescribeKongCORSResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Resource type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// Resource ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// enabled or not
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// Cross-origin Origins
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Origins")]
        public string[] Origins{ get; set; }

        /// <summary>
        /// Cross-Origin Headers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public string[] Headers{ get; set; }

        /// <summary>
        /// Cross-origin Methods
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Methods")]
        public string[] Methods{ get; set; }

        /// <summary>
        /// Cross-Origin ExposedHeaders
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposedHeaders")]
        public string[] ExposedHeaders{ get; set; }

        /// <summary>
        /// Cache time of cross-origin OPTIONS request
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAge")]
        public long? MaxAge{ get; set; }

        /// <summary>
        /// Whether cross-origin access requests are allowed to carry identity information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Credentials")]
        public bool? Credentials{ get; set; }

        /// <summary>
        /// Whether to forward cross-origin access requests to the backend
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreFlightContinue")]
        public bool? PreFlightContinue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamArraySimple(map, prefix + "Origins.", this.Origins);
            this.SetParamArraySimple(map, prefix + "Headers.", this.Headers);
            this.SetParamArraySimple(map, prefix + "Methods.", this.Methods);
            this.SetParamArraySimple(map, prefix + "ExposedHeaders.", this.ExposedHeaders);
            this.SetParamSimple(map, prefix + "MaxAge", this.MaxAge);
            this.SetParamSimple(map, prefix + "Credentials", this.Credentials);
            this.SetParamSimple(map, prefix + "PreFlightContinue", this.PreFlightContinue);
        }
    }
}

