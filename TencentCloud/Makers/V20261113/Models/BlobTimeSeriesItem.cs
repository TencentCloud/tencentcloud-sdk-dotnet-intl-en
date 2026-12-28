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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class BlobTimeSeriesItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Time bucket identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeBucket")]
        public string TimeBucket{ get; set; }

        /// <summary>
        /// <p>Number of simple (read) operations.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SimpleOps")]
        public long? SimpleOps{ get; set; }

        /// <summary>
        /// <p>Number of complex (write) operations.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplexOps")]
        public long? ComplexOps{ get; set; }

        /// <summary>
        /// <p>Public network outbound traffic (bytes).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EgressBytes")]
        public long? EgressBytes{ get; set; }

        /// <summary>
        /// <p>Inbound traffic (bytes).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressBytes")]
        public long? IngressBytes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimeBucket", this.TimeBucket);
            this.SetParamSimple(map, prefix + "SimpleOps", this.SimpleOps);
            this.SetParamSimple(map, prefix + "ComplexOps", this.ComplexOps);
            this.SetParamSimple(map, prefix + "EgressBytes", this.EgressBytes);
            this.SetParamSimple(map, prefix + "IngressBytes", this.IngressBytes);
        }
    }
}

