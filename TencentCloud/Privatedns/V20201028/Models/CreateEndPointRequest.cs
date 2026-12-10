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

namespace TencentCloud.Privatedns.V20201028.Models
{
    using System.Collections.Generic;

    public class CreateEndPointRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Endpoint name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointName")]
        public string EndPointName{ get; set; }

        /// <summary>
        /// Endpoint service ID (namely, VPC endpoint service ID).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointServiceId")]
        public string EndPointServiceId{ get; set; }

        /// <summary>
        /// Endpoint region, which should be consistent with the region of the endpoint service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointRegion")]
        public string EndPointRegion{ get; set; }

        /// <summary>
        /// Number of endpoint IP addresses.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpNum")]
        public long? IpNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndPointName", this.EndPointName);
            this.SetParamSimple(map, prefix + "EndPointServiceId", this.EndPointServiceId);
            this.SetParamSimple(map, prefix + "EndPointRegion", this.EndPointRegion);
            this.SetParamSimple(map, prefix + "IpNum", this.IpNum);
        }
    }
}

