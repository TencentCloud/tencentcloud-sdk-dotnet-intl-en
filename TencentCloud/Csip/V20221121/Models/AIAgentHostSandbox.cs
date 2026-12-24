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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AIAgentHostSandbox : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Traffic sandbox plugin installation status</p><p>Valid values:</p><ul><li>UNINSTALL: Not installed</li><li>INSTALLING: Installing</li><li>INSTALLED: Installed</li><li>INSTALL_FAIL: Installation failed</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginInstallStatus")]
        public string TrafficPluginInstallStatus{ get; set; }

        /// <summary>
        /// <p>Last active time of the traffic sandbox plugin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginActivityTime")]
        public string TrafficPluginActivityTime{ get; set; }

        /// <summary>
        /// <p>Detailed status of the traffic sandbox plugin. The specific reason is provided when installation fails.</p><p>Valid values:</p><ul><li>SUCCESS: Succeeded</li><li>NOT_SUPPORT: cgroup/netns/kernel not supported</li><li>CONTAINER_NOT_FOUND: Container not found</li><li>REQUIRE_RESTART: Target process restart required</li><li>CA_FAILED: Failed to install the CA certificate</li><li>EBPF_FAILED: Failed to mount eBPF</li><li>IPTABLE_FAILED: Failed to install iptables rules</li><li>REDIRECT_FAILED: Redirector invalid</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginStatus")]
        public string TrafficPluginStatus{ get; set; }

        /// <summary>
        /// <p>Status message of the traffic sandbox plugin (generated from the detailed status in the requested language)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginMessage")]
        public string TrafficPluginMessage{ get; set; }

        /// <summary>
        /// <p>Command sandbox plugin installation status</p><p>Valid values:</p><ul><li>UNINSTALL: Not installed</li><li>INSTALLING: Installing</li><li>INSTALLED: Installed</li><li>INSTALL_FAIL: Installation failed</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandPluginInstallStatus")]
        public string CommandPluginInstallStatus{ get; set; }

        /// <summary>
        /// <p>Automatic hook switch of the traffic sandbox. true: enabled; false: disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoHookEnable")]
        public bool? AutoHookEnable{ get; set; }

        /// <summary>
        /// <p>Statistics of each sandbox module (ACL/DLP/LLM_AUDIT)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleStat")]
        public SandboxHostStat[] ModuleStat{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TrafficPluginInstallStatus", this.TrafficPluginInstallStatus);
            this.SetParamSimple(map, prefix + "TrafficPluginActivityTime", this.TrafficPluginActivityTime);
            this.SetParamSimple(map, prefix + "TrafficPluginStatus", this.TrafficPluginStatus);
            this.SetParamSimple(map, prefix + "TrafficPluginMessage", this.TrafficPluginMessage);
            this.SetParamSimple(map, prefix + "CommandPluginInstallStatus", this.CommandPluginInstallStatus);
            this.SetParamSimple(map, prefix + "AutoHookEnable", this.AutoHookEnable);
            this.SetParamArrayObj(map, prefix + "ModuleStat.", this.ModuleStat);
        }
    }
}

