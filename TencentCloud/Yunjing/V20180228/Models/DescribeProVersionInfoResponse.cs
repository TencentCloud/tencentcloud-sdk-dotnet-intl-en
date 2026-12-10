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

namespace TencentCloud.Yunjing.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeProVersionInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Fee on yesterday (pay-as-you-go)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostPayCost")]
        public ulong? PostPayCost{ get; set; }

        /// <summary>
        /// Whether CWP Pro is activated for new servers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoOpenProVersion")]
        public bool? IsAutoOpenProVersion{ get; set; }

        /// <summary>
        /// Number of servers on CWP Pro
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProVersionNum")]
        public ulong? ProVersionNum{ get; set; }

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
            this.SetParamSimple(map, prefix + "PostPayCost", this.PostPayCost);
            this.SetParamSimple(map, prefix + "IsAutoOpenProVersion", this.IsAutoOpenProVersion);
            this.SetParamSimple(map, prefix + "ProVersionNum", this.ProVersionNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

