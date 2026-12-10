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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class KBSpaceShare : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether it has been referenced by other spaces</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSpaceShared")]
        public bool? IsSpaceShared{ get; set; }

        /// <summary>
        /// <p>Referenced spatial information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedSpaceList")]
        public Identity[] SharedSpaceList{ get; set; }

        /// <summary>
        /// <p>Shared state</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubStatus")]
        public KBShareStatus SubStatus{ get; set; }

        /// <summary>
        /// <p>Whether operation is allowed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsSpaceShared", this.IsSpaceShared);
            this.SetParamArrayObj(map, prefix + "SharedSpaceList.", this.SharedSpaceList);
            this.SetParamObj(map, prefix + "SubStatus.", this.SubStatus);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
        }
    }
}

