using Newtonsoft.Json;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace PowerAzureRun.AzureConfigParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
[DebuggerTypeProxy(typeof(PortalStringDebuggerView))]
[JsonConverter(typeof(PortalStringJsonConverter))]
public class PortalString
{
    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets</code></example>
    /// </summary>
    public string? Url
    {
        get;
        private set
        {
            field = value;
            if (field is null)
                return;

            string first = LinkCoupler.FirstDecoupledLink(field);
            UrlSplit = first.Split("/", StringSplitOptions.RemoveEmptyEntries);
        }
    }

    /// <summary><example><code>
    ///  [0] = https:
    ///  [1] = portal.azure.com
    ///  [2] = #@myorg.onmicrosoft.com✨
    ///  [3] = resource
    ///  [4] = subscriptions
    ///  [5] = ffffffff-ffff-ffff-ffff-ffffffffffff✨
    ///  [6] = resourceGroups
    ///  [7] = Dev-MyResourceGroup✨
    ///  [8] = providers
    ///  [9] = Microsoft.KeyVault✨
    /// [10] = vaults✨
    /// [11] = dev-myorg-mytool-kv✨
    /// [12] = secrets✨ <i>(optional)</i>
    /// </code></example></summary>
    private string[] UrlSplit { get; set; } = NullSplit;
    private static readonly string[] NullSplit = Enumerable.Repeat<string>(null!, 13).ToArray();

    public PortalString() { }
    public PortalString(string? url) => Url = url;
    public static PortalString FromMultiple(IEnumerable<string?> urls) => new PortalString(LinkCoupler.Couple(urls));

    public bool IsCoupled => LinkCoupler.IsCoupled(Url);

    /// <summary>
    /// <example><code>@myorg.onmicrosoft.com</code></example>
    /// </summary>
    public string Tenant => UrlSplit[2].Replace("#", "");

    /// <summary>
    /// <example><code>ffffffff-ffff-ffff-ffff-ffffffffffff</code></example>
    /// </summary>
    public string SubscriptionId => UrlSplit[5];

    /// <summary>
    /// <example><code>Dev-MyTool</code></example>
    /// </summary>
    public string ResourceGroupName => UrlSplit[7];

    /// <summary>
    /// <example><code>Microsoft.KeyVault</code></example>
    /// </summary>
    public string ResourceTypeName => UrlSplit[9];

    /// <summary>
    /// <example><code>vaults</code></example>
    /// </summary>
    public string ResourceSubdomain => UrlSplit[10];

    /// <summary>
    /// <example><code>dev-myorg-mytool-kv</code></example>
    /// </summary>
    public string ResourceName => UrlSplit[11];

    /// <summary>
    /// <example><code>secrets</code></example>
    /// <para>Optional default subpage to navigate to.</para>
    /// </summary>
    public string? NavigateTo => UrlSplit.Length >= 13 ? UrlSplit[12] : null;

    public static implicit operator PortalString?(string? s) => s is null ? null : new(s);
    public static implicit operator string?(PortalString? portal) => portal?.Url;
    public override string? ToString() => Url;

    #region Debugger Display
    private string? GetDebuggerDisplay()
    {
        return $"🔗{(ResourceName ?? "<null>").Italic()}";
    }
    private class PortalStringDebuggerView(PortalString ps)
    {
        private readonly PortalString s = ps;

        public string? Url => s.Url;
        public string? FriendlyName => s.FriendlyName;
        public bool IsCoupled => s.IsCoupled;
        public string _02_Tenant => s.Tenant;
        public string _05_SubscriptionId => s.SubscriptionId;
        public string _07_ResourceGroupName => s.ResourceGroupName;
        public string _09_ResourceTypeName => s.ResourceTypeName;
        public string _10_ResourceSubdomain => s.ResourceSubdomain;
        public string _11_ResourceName => s.ResourceName;
        public string? _12_NavigateTo => s.NavigateTo;
    }
    #endregion // Debugger Display

    #region FriendlyName
    // TODO: Improve this algorithm
    public string? FriendlyName
    {
        get
        {
            if (ResourceTypeName is null)
                return null;

            if (NamesMap.TryGetValue(ResourceTypeName, out string? friendlyName))
                return friendlyName;

            var first = NamesMap.FirstOrDefault(kvp => kvp.Key.StartsWith(ResourceTypeName));

            return first.Value ?? $"<{ResourceTypeName}>";
        }
    }

    /// <summary>
    /// <see href="https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/azure-best-practices/resource-abbreviations"/>
    /// </summary>
    private static readonly Dictionary<string, string> NamesMap = new()
    {
        #region ...
        {"Microsoft.Search/searchServices", "AI Search"},
        {"Microsoft.CognitiveServices/accounts (kind: CognitiveServices)", "Azure AI services (multi-service account)"},
        {"Microsoft.CognitiveServices/accounts (kind: AIServices)", "Foundry account"},
        {"Microsoft.CognitiveServices/accounts/projects", "Foundry account project"},
        {"Microsoft.MachineLearningServices/workspaces (kind: Hub)", "Foundry hub"},
        {"Microsoft.MachineLearningServices/workspaces (kind: Project)", "Foundry hub project"},
        {"Microsoft.VideoIndexer/accounts", "Azure AI Video Indexer"},
        {"Microsoft.MachineLearningServices/workspaces", "Azure Machine Learning workspace"},
        {"Microsoft.CognitiveServices/accounts (kind: OpenAI)", "Azure OpenAI Service"},
        {"Microsoft.BotService/botServices (kind: azurebot)", "Bot service"},
        {"Microsoft.CognitiveServices/accounts (kind: ComputerVision)", "Computer vision"},
        {"Microsoft.CognitiveServices/accounts (kind: ContentModerator)", "Content moderator"},
        {"Microsoft.CognitiveServices/accounts (kind: ContentSafety)", "Content safety"},
        {"Microsoft.CognitiveServices/accounts (kind: CustomVision.Prediction)", "Custom vision (prediction)"},
        {"Microsoft.CognitiveServices/accounts (kind: CustomVision.Training)", "Custom vision (training)"},
        {"Microsoft.CognitiveServices/accounts (kind: FormRecognizer)", "Document intelligence"},
        {"Microsoft.CognitiveServices/accounts (kind: Face)", "Face API"},
        {"Microsoft.CognitiveServices/accounts (kind: HealthInsights)", "Health Insights"},
        {"Microsoft.CognitiveServices/accounts (kind: ImmersiveReader)", "Immersive reader"},
        {"Microsoft.CognitiveServices/accounts (kind: TextAnalytics)", "Language service"},
        {"Microsoft.CognitiveServices/accounts (kind: SpeechServices)", "Speech service"},
        {"Microsoft.CognitiveServices/accounts (kind: TextTranslation)", "Translator"},
        {"Microsoft.AnalysisServices/servers", "Azure Analysis Services server"},
        {"Microsoft.Databricks/workspaces/accessConnectors", "Azure Databricks Access Connector"},
        {"Microsoft.Databricks/workspaces", "Azure Databricks workspace"},
        {"Microsoft.Kusto/clusters", "Azure Data Explorer cluster"},
        {"Microsoft.Kusto/clusters/databases", "Azure Data Explorer cluster database"},
        {"Microsoft.DataFactory/factories", "Azure Data Factory"},
        {"Microsoft.DigitalTwins/digitalTwinsInstances", "Azure Digital Twin instance"},
        {"Microsoft.StreamAnalytics/cluster", "Azure Stream Analytics"},
        {"Microsoft.Synapse/privateLinkHubs", "Azure Synapse Analytics private link hub"},
        {"Microsoft.Synapse/workspaces/sqlPools", "Azure Synapse Analytics SQL Dedicated Pool"},
        {"Microsoft.Synapse/workspaces/bigDataPools", "Azure Synapse Analytics Spark Pool"},
        {"Microsoft.Synapse/workspaces", "Azure Synapse Analytics workspaces"},
        {"Microsoft.DataLakeStore/accounts", "Data Lake Store account"},
        {"Microsoft.EventHub/namespaces", "Event Hubs namespace"},
        {"Microsoft.EventHub/namespaces/eventHubs", "Event hub"},
        {"Microsoft.EventGrid/domains", "Event Grid domain"},
        {"Microsoft.EventGrid/namespaces", "Event Grid namespace"},
        {"Microsoft.EventGrid/eventSubscriptions", "Event Grid subscriptions"},
        {"Microsoft.EventGrid/domains/topics", "Event Grid topic"},
        {"Microsoft.EventGrid/systemTopics", "Event Grid system topic"},
        {"Microsoft.Fabric/capacities", "Fabric Capacity"},
        //{"Microsoft.HDInsight/clusters", "HDInsight - Hadoop cluster"},
        //{"Microsoft.HDInsight/clusters", "HDInsight - HBase cluster"},
        //{"Microsoft.HDInsight/clusters", "HDInsight - Kafka cluster"},
        //{"Microsoft.HDInsight/clusters", "HDInsight - Spark cluster"},
        //{"Microsoft.HDInsight/clusters", "HDInsight - Storm cluster"},
        //{"Microsoft.HDInsight/clusters", "HDInsight - ML Services cluster"},
        {"Microsoft.Devices/IotHubs", "IoT hub"},
        {"Microsoft.Devices/provisioningServices", "Provisioning services"},
        {"Microsoft.Devices/provisioningServices/certificates", "Provisioning services certificate"},
        {"Microsoft.PowerBIDedicated/capacities", "Power BI Embedded"},
        {"Microsoft.TimeSeriesInsights/environments", "Time Series Insights environment"},
        //{"Microsoft.Web/hostingEnvironments", "App Service environment"},
        {"Microsoft.Web/serverFarms", "App Service plan"},
        {"Microsoft.LoadTestService/loadTests", "Azure Load Testing instance"},
        {"Microsoft.Compute/availabilitySets", "Availability set"},
        {"Microsoft.HybridCompute/machines", "Azure Arc enabled server"},
        {"Microsoft.Kubernetes/connectedClusters", "Azure Arc enabled Kubernetes cluster"},
        {"Microsoft.HybridCompute/privateLinkScopes", "Azure Arc private link scope"},
        {"Microsoft.HybridCompute/gateways", "Azure Arc gateway"},
        {"Microsoft.Batch/batchAccounts", "Batch accounts"},
        {"Microsoft.Compute/cloudServices", "Cloud service"},
        {"Microsoft.Communication/communicationServices", "Communication Services"},
        {"Microsoft.Compute/diskEncryptionSets", "Disk encryption set"},
        //{"Microsoft.Web/sites", "Function app"},
        {"Microsoft.Compute/galleries", "Gallery"},
        {"Microsoft.Web/hostingEnvironments", "Hosting environment"},
        {"Microsoft.VirtualMachineImages/imageTemplates", "Image template"},
        {"Microsoft.Compute/disks", "Managed disk (OS)"},
        //{"Microsoft.Compute/disks", "Managed disk (data)"},
        {"Microsoft.NotificationHubs/namespaces/notificationHubs", "Notification Hubs"},
        {"Microsoft.NotificationHubs/namespaces", "Notification Hubs namespace"},
        {"Microsoft.Compute/proximityPlacementGroups", "Proximity placement group"},
        {"Microsoft.Compute/restorePointCollections", "Restore point collection"},
        {"Microsoft.Compute/snapshots", "Snapshot"},
        {"Microsoft.Web/staticSites", "Static web app"},
        {"Microsoft.Compute/virtualMachines", "Virtual machine"},
        {"Microsoft.Compute/virtualMachineScaleSets", "Virtual machine scale set"},
        {"Microsoft.Maintenance/maintenanceConfigurations", "Virtual machine maintenance configuration"},
        //{"Microsoft.Storage/storageAccounts", "VM storage account"},
        //{"Microsoft.Web/sites", "Web app"},
        {"Microsoft.Web/sites", "Web app or Function app"},
        {"Microsoft.ContainerService/managedClusters", "AKS cluster"},
        {"Microsoft.ContainerService/managedClusters/agentPools (mode: System)", "AKS system node pool"},
        {"Microsoft.ContainerService/managedClusters/agentPools (mode: User)", "AKS user node pool"},
        {"Microsoft.App/containerApps", "Container apps"},
        {"Microsoft.App/managedEnvironments", "Container apps environment"},
        {"Microsoft.App/jobs", "Container apps job"},
        {"Microsoft.ContainerRegistry/registries", "Container registry"},
        {"Microsoft.ContainerInstance/containerGroups", "Container instance"},
        {"Microsoft.ServiceFabric/clusters", "Service Fabric cluster"},
        {"Microsoft.ServiceFabric/managedClusters", "Service Fabric managed cluster"},
        {"Microsoft.DocumentDB/databaseAccounts/sqlDatabases", "Azure Cosmos DB database"},
        //{"Microsoft.DocumentDB/databaseAccounts", "Azure Cosmos DB for Apache Cassandra account"},
        //{"Microsoft.DocumentDB/databaseAccounts", "Azure Cosmos DB for MongoDB account"},
        //{"Microsoft.DocumentDb/databaseAccounts", "Azure Cosmos DB for NoSQL account"},
        //{"Microsoft.DocumentDb/databaseAccounts", "Azure Cosmos DB for Table account"},
        //{"Microsoft.DocumentDb/databaseAccounts", "Azure Cosmos DB for Apache Gremlin account"},
        {"Microsoft.DBforPostgreSQL/serverGroupsv2", "Azure Cosmos DB PostgreSQL cluster"},
        {"Microsoft.Cache/Redis", "Azure Cache for Redis instance"},
        {"Microsoft.Cache/RedisEnterprise", "Azure Managed Redis"},
        {"Microsoft.Sql/servers", "Azure SQL Database server"},
        {"Microsoft.Sql/servers/databases", "Azure SQL database"},
        {"Microsoft.Sql/servers/jobAgents", "Azure SQL Elastic Job agent"},
        {"Microsoft.Sql/servers/elasticpool", "Azure SQL Elastic Pool"},
        {"Microsoft.DBforMySQL/servers", "MySQL database"},
        {"Microsoft.DBforPostgreSQL/servers", "PostgreSQL database"},
        {"Microsoft.Sql/managedInstances", "SQL Managed Instance"},
        {"Microsoft.AppConfiguration/configurationStores", "App Configuration store"},
        {"Microsoft.Maps/accounts", "Maps account"},
        {"Microsoft.SignalRService/SignalR", "SignalR"},
        {"Microsoft.SignalRService/webPubSub", "WebPubSub"},
        {"Microsoft.Dashboard/grafana", "Azure Managed Grafana"},
        {"Microsoft.ApiManagement/service", "API management service instance"},
        {"Microsoft.Logic/integrationAccounts", "Integration account"},
        {"Microsoft.Logic/workflows", "Logic app"},
        {"Microsoft.ServiceBus/namespaces", "Service Bus namespace"},
        {"Microsoft.ServiceBus/namespaces/queues", "Service Bus queue"},
        {"Microsoft.ServiceBus/namespaces/topics", "Service Bus topic"},
        {"Microsoft.ServiceBus/namespaces/topics/subscriptions", "Service Bus topic subscription"},
        {"Microsoft.Automation/automationAccounts", "Automation account"},
        {"Microsoft.Authorization/policyDefinitions", "Azure Policy definition"},
        {"Microsoft.Insights/components", "Application Insights"},
        {"Microsoft.Insights/actionGroups", "Azure Monitor action group"},
        {"Microsoft.Insights/dataCollectionRules", "Azure Monitor data collection rule"},
        {"Microsoft.AlertsManagement/actionRules", "Azure Monitor alert processing rule"},
        {"Microsoft.Insights/dataCollectionEndpoints", "Data collection endpoint"},
        {"Microsoft.Resources/deploymentScripts", "Deployment scripts"},
        {"Microsoft.OperationalInsights/workspaces", "Log Analytics workspace"},
        {"Microsoft.OperationalInsights/querypacks", "Log Analytics query packs"},
        {"Microsoft.Management/managementGroups", "Management group"},
        {"Microsoft.Purview/accounts", "Microsoft Purview instance"},
        {"Microsoft.Resources/resourceGroups", "Resource group"},
        {"Microsoft.Resources/templateSpecs", "Template specs name"},
        {"Microsoft.Migrate/assessmentProjects", "Azure Migrate project"},
        {"Microsoft.DataMigration/services", "Database Migration Service instance"},
        {"Microsoft.RecoveryServices/vaults", "Recovery Services vault"},
        {"Microsoft.Network/applicationGateways", "Application gateway"},
        {"Microsoft.Network/applicationSecurityGroups", "Application security group (ASG)"},
        {"Microsoft.Cdn/profiles", "CDN profile"},
        {"Microsoft.Cdn/profiles/endpoints", "CDN endpoint"},
        {"Microsoft.Network/connections", "Connections"},
        {"Microsoft.Network/dnsZones", "DNS"},
        {"Microsoft.Network/dnsForwardingRulesets", "DNS forwarding ruleset"},
        {"Microsoft.Network/dnsResolvers", "DNS private resolver"},
        {"Microsoft.Network/dnsResolvers/inboundEndpoints", "DNS private resolver inbound endpoint"},
        {"Microsoft.Network/dnsResolvers/outboundEndpoints", "DNS private resolver outbound endpoint"},
        {"Microsoft.Network/privateDnsZones", "DNS zone"},
        {"Microsoft.Network/azureFirewalls", "Firewall"},
        {"Microsoft.Network/firewallPolicies", "Firewall policy"},
        {"Microsoft.Network/expressRouteCircuits", "ExpressRoute circuit"},
        {"Microsoft.Network/expressRoutePorts", "ExpressRoute direct"},
        //{"Microsoft.Network/virtualNetworkGateways", "ExpressRoute gateway"},
        //{"Microsoft.Cdn/profiles", "Front Door (Standard/Premium) profile"},
        {"Microsoft.Cdn/profiles/afdEndpoints", "Front Door (Standard/Premium) endpoint"},
        {"Microsoft.Network/frontdoorWebApplicationFirewallPolicies", "Front Door firewall policy"},
        {"Microsoft.Network/frontDoors", "Front Door (classic)"},
        {"Microsoft.Network/ipGroups", "IP group"},
        //{"Microsoft.Network/loadBalancers", "Load balancer (internal)"},
                {"Microsoft.Network/loadBalancers", "Load balancer"},
        //{"Microsoft.Network/loadBalancers", "Load balancer (external)"},
        {"Microsoft.Network/loadBalancers/inboundNatRules", "Load balancer rule"},
        {"Microsoft.Network/localNetworkGateways", "Local network gateway"},
        {"Microsoft.Network/natGateways", "NAT gateway"},
        {"Microsoft.Network/networkInterfaces", "Network interface (NIC)"},
        {"Microsoft.Network/networkSecurityPerimeters", "Network security perimeter"},
        {"Microsoft.Network/networkSecurityGroups", "Network security group (NSG)"},
        {"Microsoft.Network/networkSecurityGroups/securityRules", "Network security group (NSG) security rules"},
        {"Microsoft.Network/networkWatchers", "Network Watcher"},
        {"Microsoft.Network/privateLinkServices", "Private Link"},
        {"Microsoft.Network/privateEndpoints", "Private endpoint"},
        {"Microsoft.Network/publicIPAddresses", "Public IP address"},
        {"Microsoft.Network/publicIPPrefixes", "Public IP address prefix"},
        {"Microsoft.Network/routeFilters", "Route filter"},
        //{"Microsoft.Network/virtualHubs", "Route server"},
        {"Microsoft.Network/routeTables", "Route table"},
        {"Microsoft.Network/serviceEndPointPolicies", "Service endpoint policy"},
        {"Microsoft.Network/trafficManagerProfiles", "Traffic Manager profile"},
        {"Microsoft.Network/routeTables/routes", "User defined route (UDR)"},
        {"Microsoft.Network/virtualNetworks", "Virtual network"},
        //{"Microsoft.Network/virtualNetworkGateways", "Virtual network gateway"},
        {"Microsoft.Network/networkManagers", "Virtual network manager"},
        {"Microsoft.Network/virtualNetworks/virtualNetworkPeerings", "Virtual network peering"},
        {"Microsoft.Network/virtualNetworks/subnets", "Virtual network subnet"},
        {"Microsoft.Network/virtualWans", "Virtual WAN"},
        //{"Microsoft.Network/virtualHubs", "Virtual WAN Hub"},
        {"Microsoft.Network/bastionHosts", "Azure Bastion"},
        {"Microsoft.KeyVault/vaults", "Key vault"},
        {"Microsoft.KeyVault/managedHSMs", "Key Vault Managed HSM"},
        {"Microsoft.ManagedIdentity/userAssignedIdentities", "Managed identity"},
        {"Microsoft.Compute/sshPublicKeys", "SSH key"},
        {"Microsoft.Network/vpnGateways", "VPN Gateway"},
        {"Microsoft.Network/vpnGateways/vpnConnections", "VPN connection"},
        {"Microsoft.Network/vpnGateways/vpnSites", "VPN site"},
        //{"Microsoft.Network/firewallPolicies", "Web Application Firewall (WAF) policy"},
        {"Microsoft.Network/firewallPolicies/ruleGroups", "Web Application Firewall (WAF) policy rule group"},
        {"Microsoft.DataProtection/backupVaults", "Backup Vault name"},
        {"Microsoft.DataProtection/backupVaults/backupPolicies", "Backup Vault policy"},
        {"Microsoft.Storage/storageAccounts/fileServices/shares", "File share"},
        {"Microsoft.Storage/storageAccounts", "Storage account"},
        {"Microsoft.StorageSync/storageSyncServices", "Storage Sync Service name"},
        {"Microsoft.DesktopVirtualization/hostPools", "Virtual desktop host pool"},
        {"Microsoft.DesktopVirtualization/applicationGroups", "Virtual desktop application group"},
        {"Microsoft.DesktopVirtualization/workspaces", "Virtual desktop workspace"},
        {"Microsoft.DesktopVirtualization/scalingPlans", "Virtual desktop scaling plan"},
        #endregion // ...
    };
    #endregion // FriendlyName
}

// Parses a PortalString from JSON.
// Handles either a single URL, or an array of URLs.
public sealed class PortalStringJsonConverter : JsonConverter<PortalString>
{
    public override void WriteJson(JsonWriter writer, PortalString? value, JsonSerializer serializer)
    {
        if (value is null)
            writer.WriteValue(value?.Url);

        else if (value.IsCoupled)
            serializer.Serialize(writer, LinkCoupler.Decouple(value.Url!));

        else
            writer.WriteValue(value?.Url);
    }

    public override PortalString? ReadJson(
        JsonReader reader,
        Type objectType,
        PortalString? existingValue,
        bool hasExistingValue,
        JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return new PortalString(null);

        else if (reader.TokenType == JsonToken.StartArray)
        {
            string[] arrayValues = serializer.Deserialize<string[]>(reader)!;
            return PortalString.FromMultiple(arrayValues);
        }

        else if (reader.TokenType != JsonToken.String)
            throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing PortalString.");

        string? url = (string?)reader.Value;
        return new PortalString(url);
    }
}
