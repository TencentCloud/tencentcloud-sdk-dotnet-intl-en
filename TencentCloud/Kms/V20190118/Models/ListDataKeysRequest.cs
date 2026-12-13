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

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class ListDataKeysRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Same meaning as Offset in SQL queries. Indicates that this retrieval starts from the Offset-th element of the array arranged in a certain order. The default value is 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>Same meaning as Limit in SQL queries. Indicates that a maximum of Limit elements are obtained this time. The default value is 10, and the maximum value is 200.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>Filter by creator role. The default value 0 indicates data keys created by the user, and 1 indicates data keys automatically created by other authorized cloud products.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public ulong? Role{ get; set; }

        /// <summary>
        /// <p>HSM cluster ID corresponding to KMS Advanced Edition (valid only for KMS Exclusive/Managed service instances). You can obtain it by calling the API to query the HSM cluster list or view it on the cluster page in the console.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HsmClusterId")]
        public string HsmClusterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "HsmClusterId", this.HsmClusterId);
        }
    }
}

