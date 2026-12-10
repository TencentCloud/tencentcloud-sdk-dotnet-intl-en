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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ProxyGroupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Database Proxy Group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyGroup")]
        public ProxyGroup ProxyGroup{ get; set; }

        /// <summary>
        /// Read-write separation info of the Database Proxy Group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyGroupRwInfo")]
        public ProxyGroupRwInfo ProxyGroupRwInfo{ get; set; }

        /// <summary>
        /// Database proxy node info
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyNodes")]
        public ProxyNodeInfo[] ProxyNodes{ get; set; }

        /// <summary>
        /// Database proxy connection pool information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPool")]
        public ProxyConnectionPoolInfo ConnectionPool{ get; set; }

        /// <summary>
        /// Database proxy network info
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetAddrInfos")]
        public NetAddr[] NetAddrInfos{ get; set; }

        /// <summary>
        /// Task set of the database proxy
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public ObjectTask[] Tasks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ProxyGroup.", this.ProxyGroup);
            this.SetParamObj(map, prefix + "ProxyGroupRwInfo.", this.ProxyGroupRwInfo);
            this.SetParamArrayObj(map, prefix + "ProxyNodes.", this.ProxyNodes);
            this.SetParamObj(map, prefix + "ConnectionPool.", this.ConnectionPool);
            this.SetParamArrayObj(map, prefix + "NetAddrInfos.", this.NetAddrInfos);
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
        }
    }
}

