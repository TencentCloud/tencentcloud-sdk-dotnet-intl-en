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

namespace TencentCloud.Tdid.V20210519.Models
{
    using System.Collections.Generic;

    public class GetAgencyTDidResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The prefix (fixed).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prefix")]
        public string Prefix{ get; set; }

        /// <summary>
        /// The details of the DID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identity")]
        public Identity[] Identity{ get; set; }

        /// <summary>
        /// The unique request ID, which is returned for each request. RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Prefix", this.Prefix);
            this.SetParamArrayObj(map, prefix + "Identity.", this.Identity);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

