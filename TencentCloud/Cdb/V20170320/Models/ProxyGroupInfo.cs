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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class ProxyGroupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Proxy group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyGroupId")]
        public string ProxyGroupId{ get; set; }

        /// <summary>
        /// proxy version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyVersion")]
        public string ProxyVersion{ get; set; }

        /// <summary>
        /// Proxy supports edition upgrade
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportUpgradeProxyVersion")]
        public string SupportUpgradeProxyVersion{ get; set; }

        /// <summary>
        /// Agent status. 0 - Initializing, 1 - Online, 2 - Online - Read-write separation, 3 - Offline, 4 - Terminated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Agent task status, Upgrading - upgrading, UpgradeTo - upgrade pending switch, UpgradeSwitching - upgrade and switch in progress, ProxyCreateAddress - configuring address, ProxyModifyAddress - changing address, ProxyCloseAddress - closing address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public string TaskStatus{ get; set; }

        /// <summary>
        /// Proxy group node information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyNode")]
        public ProxyNode[] ProxyNode{ get; set; }

        /// <summary>
        /// Proxy group address information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyAddress")]
        public ProxyAddress[] ProxyAddress{ get; set; }

        /// <summary>
        /// Connection pool threshold
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPoolLimit")]
        public ulong? ConnectionPoolLimit{ get; set; }

        /// <summary>
        /// Support creating an address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportCreateProxyAddress")]
        public bool? SupportCreateProxyAddress{ get; set; }

        /// <summary>
        /// cdb version required for proxy version upgrade
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportUpgradeProxyMysqlVersion")]
        public string SupportUpgradeProxyMysqlVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProxyGroupId", this.ProxyGroupId);
            this.SetParamSimple(map, prefix + "ProxyVersion", this.ProxyVersion);
            this.SetParamSimple(map, prefix + "SupportUpgradeProxyVersion", this.SupportUpgradeProxyVersion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamArrayObj(map, prefix + "ProxyNode.", this.ProxyNode);
            this.SetParamArrayObj(map, prefix + "ProxyAddress.", this.ProxyAddress);
            this.SetParamSimple(map, prefix + "ConnectionPoolLimit", this.ConnectionPoolLimit);
            this.SetParamSimple(map, prefix + "SupportCreateProxyAddress", this.SupportCreateProxyAddress);
            this.SetParamSimple(map, prefix + "SupportUpgradeProxyMysqlVersion", this.SupportUpgradeProxyMysqlVersion);
        }
    }
}

